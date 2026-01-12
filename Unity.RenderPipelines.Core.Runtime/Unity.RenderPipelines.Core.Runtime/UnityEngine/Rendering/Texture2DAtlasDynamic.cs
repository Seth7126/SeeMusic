using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Experimental.Rendering;

namespace UnityEngine.Rendering
{
	// Token: 0x02000132 RID: 306
	public class Texture2DAtlasDynamic : Object
	{
		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06000E89 RID: 3721 RVA: 0x000464B0 File Offset: 0x000446B0
		public unsafe RTHandle AtlasTexture
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture2DAtlasDynamic.NativeMethodInfoPtr_get_AtlasTexture_Public_get_RTHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RTHandle>(intPtr3) : null;
			}
		}

		// Token: 0x06000E8A RID: 3722 RVA: 0x00046508 File Offset: 0x00044708
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933781, XrefRangeEnd = 933802, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Texture2DAtlasDynamic(int width, int height, int capacity, GraphicsFormat format)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Texture2DAtlasDynamic>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref capacity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref format;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture2DAtlasDynamic.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_GraphicsFormat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E8B RID: 3723 RVA: 0x000465A0 File Offset: 0x000447A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933802, XrefRangeEnd = 933818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Texture2DAtlasDynamic(int width, int height, int capacity, RTHandle atlasTexture)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Texture2DAtlasDynamic>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref width;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref capacity;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(atlasTexture);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture2DAtlasDynamic.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_RTHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E8C RID: 3724 RVA: 0x0004663C File Offset: 0x0004483C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933818, XrefRangeEnd = 933829, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Release()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture2DAtlasDynamic.NativeMethodInfoPtr_Release_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E8D RID: 3725 RVA: 0x00046680 File Offset: 0x00044880
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933829, XrefRangeEnd = 933838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetAllocator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture2DAtlasDynamic.NativeMethodInfoPtr_ResetAllocator_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000E8E RID: 3726 RVA: 0x000466C4 File Offset: 0x000448C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933838, XrefRangeEnd = 933846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool AddTexture(CommandBuffer cmd, out Vector4 scaleOffset, Texture texture)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture2DAtlasDynamic.NativeMethodInfoPtr_AddTexture_Public_Boolean_CommandBuffer_byref_Vector4_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E8F RID: 3727 RVA: 0x00046758 File Offset: 0x00044958
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933846, XrefRangeEnd = 933850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsCached(out Vector4 scaleOffset, int key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &scaleOffset;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture2DAtlasDynamic.NativeMethodInfoPtr_IsCached_Public_Boolean_byref_Vector4_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E90 RID: 3728 RVA: 0x000467D0 File Offset: 0x000449D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933850, XrefRangeEnd = 933857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool EnsureTextureSlot(out bool isUploadNeeded, out Vector4 scaleOffset, int key, int width, int height)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &isUploadNeeded;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &scaleOffset;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref key;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture2DAtlasDynamic.NativeMethodInfoPtr_EnsureTextureSlot_Public_Boolean_byref_Boolean_byref_Vector4_Int32_Int32_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000E91 RID: 3729 RVA: 0x00046880 File Offset: 0x00044A80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 933857, XrefRangeEnd = 933870, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleaseTextureSlot(int key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref key;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Texture2DAtlasDynamic.NativeMethodInfoPtr_ReleaseTextureSlot_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000E92 RID: 3730 RVA: 0x000468D4 File Offset: 0x00044AD4
		// Note: this type is marked as 'beforefieldinit'.
		static Texture2DAtlasDynamic()
		{
			Il2CppClassPointerStore<Texture2DAtlasDynamic>.NativeClassPtr = IL2CPP.GetIl2CppClass("Unity.RenderPipelines.Core.Runtime.dll", "UnityEngine.Rendering", "Texture2DAtlasDynamic");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Texture2DAtlasDynamic>.NativeClassPtr);
			Texture2DAtlasDynamic.NativeFieldInfoPtr_m_AtlasTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Texture2DAtlasDynamic>.NativeClassPtr, "m_AtlasTexture");
			Texture2DAtlasDynamic.NativeFieldInfoPtr_isAtlasTextureOwner = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Texture2DAtlasDynamic>.NativeClassPtr, "isAtlasTextureOwner");
			Texture2DAtlasDynamic.NativeFieldInfoPtr_m_Width = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Texture2DAtlasDynamic>.NativeClassPtr, "m_Width");
			Texture2DAtlasDynamic.NativeFieldInfoPtr_m_Height = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Texture2DAtlasDynamic>.NativeClassPtr, "m_Height");
			Texture2DAtlasDynamic.NativeFieldInfoPtr_m_Format = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Texture2DAtlasDynamic>.NativeClassPtr, "m_Format");
			Texture2DAtlasDynamic.NativeFieldInfoPtr_m_AtlasAllocator = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Texture2DAtlasDynamic>.NativeClassPtr, "m_AtlasAllocator");
			Texture2DAtlasDynamic.NativeFieldInfoPtr_m_AllocationCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Texture2DAtlasDynamic>.NativeClassPtr, "m_AllocationCache");
			Texture2DAtlasDynamic.NativeMethodInfoPtr_get_AtlasTexture_Public_get_RTHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlasDynamic>.NativeClassPtr, 100664784);
			Texture2DAtlasDynamic.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_GraphicsFormat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlasDynamic>.NativeClassPtr, 100664785);
			Texture2DAtlasDynamic.NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_RTHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlasDynamic>.NativeClassPtr, 100664786);
			Texture2DAtlasDynamic.NativeMethodInfoPtr_Release_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlasDynamic>.NativeClassPtr, 100664787);
			Texture2DAtlasDynamic.NativeMethodInfoPtr_ResetAllocator_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlasDynamic>.NativeClassPtr, 100664788);
			Texture2DAtlasDynamic.NativeMethodInfoPtr_AddTexture_Public_Boolean_CommandBuffer_byref_Vector4_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlasDynamic>.NativeClassPtr, 100664789);
			Texture2DAtlasDynamic.NativeMethodInfoPtr_IsCached_Public_Boolean_byref_Vector4_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlasDynamic>.NativeClassPtr, 100664790);
			Texture2DAtlasDynamic.NativeMethodInfoPtr_EnsureTextureSlot_Public_Boolean_byref_Boolean_byref_Vector4_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlasDynamic>.NativeClassPtr, 100664791);
			Texture2DAtlasDynamic.NativeMethodInfoPtr_ReleaseTextureSlot_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Texture2DAtlasDynamic>.NativeClassPtr, 100664792);
		}

		// Token: 0x06000E93 RID: 3731 RVA: 0x00003BB0 File Offset: 0x00001DB0
		public Texture2DAtlasDynamic(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06000E94 RID: 3732 RVA: 0x00046A44 File Offset: 0x00044C44
		// (set) Token: 0x06000E95 RID: 3733 RVA: 0x00046A78 File Offset: 0x00044C78
		public unsafe RTHandle m_AtlasTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlasDynamic.NativeFieldInfoPtr_m_AtlasTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RTHandle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlasDynamic.NativeFieldInfoPtr_m_AtlasTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06000E96 RID: 3734 RVA: 0x00046AA0 File Offset: 0x00044CA0
		// (set) Token: 0x06000E97 RID: 3735 RVA: 0x00046AC8 File Offset: 0x00044CC8
		public unsafe bool isAtlasTextureOwner
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlasDynamic.NativeFieldInfoPtr_isAtlasTextureOwner);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlasDynamic.NativeFieldInfoPtr_isAtlasTextureOwner)) = value;
			}
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06000E98 RID: 3736 RVA: 0x00046AEC File Offset: 0x00044CEC
		// (set) Token: 0x06000E99 RID: 3737 RVA: 0x00046B14 File Offset: 0x00044D14
		public unsafe int m_Width
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlasDynamic.NativeFieldInfoPtr_m_Width);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlasDynamic.NativeFieldInfoPtr_m_Width)) = value;
			}
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06000E9A RID: 3738 RVA: 0x00046B38 File Offset: 0x00044D38
		// (set) Token: 0x06000E9B RID: 3739 RVA: 0x00046B60 File Offset: 0x00044D60
		public unsafe int m_Height
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlasDynamic.NativeFieldInfoPtr_m_Height);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlasDynamic.NativeFieldInfoPtr_m_Height)) = value;
			}
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06000E9C RID: 3740 RVA: 0x00046B84 File Offset: 0x00044D84
		// (set) Token: 0x06000E9D RID: 3741 RVA: 0x00046BAC File Offset: 0x00044DAC
		public unsafe GraphicsFormat m_Format
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlasDynamic.NativeFieldInfoPtr_m_Format);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlasDynamic.NativeFieldInfoPtr_m_Format)) = value;
			}
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06000E9E RID: 3742 RVA: 0x00046BD0 File Offset: 0x00044DD0
		// (set) Token: 0x06000E9F RID: 3743 RVA: 0x00046C04 File Offset: 0x00044E04
		public unsafe AtlasAllocatorDynamic m_AtlasAllocator
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlasDynamic.NativeFieldInfoPtr_m_AtlasAllocator);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AtlasAllocatorDynamic>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlasDynamic.NativeFieldInfoPtr_m_AtlasAllocator), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06000EA0 RID: 3744 RVA: 0x00046C2C File Offset: 0x00044E2C
		// (set) Token: 0x06000EA1 RID: 3745 RVA: 0x00046C60 File Offset: 0x00044E60
		public unsafe Dictionary<int, Vector4> m_AllocationCache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlasDynamic.NativeFieldInfoPtr_m_AllocationCache);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, Vector4>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Texture2DAtlasDynamic.NativeFieldInfoPtr_m_AllocationCache), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000AB1 RID: 2737
		private static readonly IntPtr NativeFieldInfoPtr_m_AtlasTexture;

		// Token: 0x04000AB2 RID: 2738
		private static readonly IntPtr NativeFieldInfoPtr_isAtlasTextureOwner;

		// Token: 0x04000AB3 RID: 2739
		private static readonly IntPtr NativeFieldInfoPtr_m_Width;

		// Token: 0x04000AB4 RID: 2740
		private static readonly IntPtr NativeFieldInfoPtr_m_Height;

		// Token: 0x04000AB5 RID: 2741
		private static readonly IntPtr NativeFieldInfoPtr_m_Format;

		// Token: 0x04000AB6 RID: 2742
		private static readonly IntPtr NativeFieldInfoPtr_m_AtlasAllocator;

		// Token: 0x04000AB7 RID: 2743
		private static readonly IntPtr NativeFieldInfoPtr_m_AllocationCache;

		// Token: 0x04000AB8 RID: 2744
		private static readonly IntPtr NativeMethodInfoPtr_get_AtlasTexture_Public_get_RTHandle_0;

		// Token: 0x04000AB9 RID: 2745
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_GraphicsFormat_0;

		// Token: 0x04000ABA RID: 2746
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Int32_Int32_Int32_RTHandle_0;

		// Token: 0x04000ABB RID: 2747
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Void_0;

		// Token: 0x04000ABC RID: 2748
		private static readonly IntPtr NativeMethodInfoPtr_ResetAllocator_Public_Void_0;

		// Token: 0x04000ABD RID: 2749
		private static readonly IntPtr NativeMethodInfoPtr_AddTexture_Public_Boolean_CommandBuffer_byref_Vector4_Texture_0;

		// Token: 0x04000ABE RID: 2750
		private static readonly IntPtr NativeMethodInfoPtr_IsCached_Public_Boolean_byref_Vector4_Int32_0;

		// Token: 0x04000ABF RID: 2751
		private static readonly IntPtr NativeMethodInfoPtr_EnsureTextureSlot_Public_Boolean_byref_Boolean_byref_Vector4_Int32_Int32_Int32_0;

		// Token: 0x04000AC0 RID: 2752
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseTextureSlot_Public_Void_Int32_0;
	}
}
