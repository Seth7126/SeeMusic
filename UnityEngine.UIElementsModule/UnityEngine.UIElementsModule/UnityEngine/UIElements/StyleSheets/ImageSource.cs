using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x0200035C RID: 860
	public sealed class ImageSource : ValueType
	{
		// Token: 0x06002E99 RID: 11929 RVA: 0x000DA144 File Offset: 0x000D8344
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 674776, XrefRangeEnd = 674789, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsNull()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ImageSource.NativeMethodInfoPtr_IsNull_Public_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002E9A RID: 11930 RVA: 0x000DA19C File Offset: 0x000D839C
		// Note: this type is marked as 'beforefieldinit'.
		static ImageSource()
		{
			Il2CppClassPointerStore<ImageSource>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.StyleSheets", "ImageSource");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ImageSource>.NativeClassPtr);
			ImageSource.NativeFieldInfoPtr_texture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImageSource>.NativeClassPtr, "texture");
			ImageSource.NativeFieldInfoPtr_sprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImageSource>.NativeClassPtr, "sprite");
			ImageSource.NativeFieldInfoPtr_vectorImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImageSource>.NativeClassPtr, "vectorImage");
			ImageSource.NativeFieldInfoPtr_renderTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ImageSource>.NativeClassPtr, "renderTexture");
			ImageSource.NativeMethodInfoPtr_IsNull_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ImageSource>.NativeClassPtr, 100668536);
		}

		// Token: 0x06002E9B RID: 11931 RVA: 0x0000679C File Offset: 0x0000499C
		public ImageSource(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002E9C RID: 11932 RVA: 0x000DA230 File Offset: 0x000D8430
		public ImageSource()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ImageSource>.NativeClassPtr))
		{
		}

		// Token: 0x17000ECB RID: 3787
		// (get) Token: 0x06002E9D RID: 11933 RVA: 0x000DA244 File Offset: 0x000D8444
		// (set) Token: 0x06002E9E RID: 11934 RVA: 0x000DA278 File Offset: 0x000D8478
		public unsafe Texture2D texture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageSource.NativeFieldInfoPtr_texture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture2D>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageSource.NativeFieldInfoPtr_texture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ECC RID: 3788
		// (get) Token: 0x06002E9F RID: 11935 RVA: 0x000DA2A0 File Offset: 0x000D84A0
		// (set) Token: 0x06002EA0 RID: 11936 RVA: 0x000DA2D4 File Offset: 0x000D84D4
		public unsafe Sprite sprite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageSource.NativeFieldInfoPtr_sprite);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageSource.NativeFieldInfoPtr_sprite), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ECD RID: 3789
		// (get) Token: 0x06002EA1 RID: 11937 RVA: 0x000DA2FC File Offset: 0x000D84FC
		// (set) Token: 0x06002EA2 RID: 11938 RVA: 0x000DA330 File Offset: 0x000D8530
		public unsafe VectorImage vectorImage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageSource.NativeFieldInfoPtr_vectorImage);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VectorImage>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageSource.NativeFieldInfoPtr_vectorImage), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000ECE RID: 3790
		// (get) Token: 0x06002EA3 RID: 11939 RVA: 0x000DA358 File Offset: 0x000D8558
		// (set) Token: 0x06002EA4 RID: 11940 RVA: 0x000DA38C File Offset: 0x000D858C
		public unsafe RenderTexture renderTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageSource.NativeFieldInfoPtr_renderTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ImageSource.NativeFieldInfoPtr_renderTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04002100 RID: 8448
		private static readonly IntPtr NativeFieldInfoPtr_texture;

		// Token: 0x04002101 RID: 8449
		private static readonly IntPtr NativeFieldInfoPtr_sprite;

		// Token: 0x04002102 RID: 8450
		private static readonly IntPtr NativeFieldInfoPtr_vectorImage;

		// Token: 0x04002103 RID: 8451
		private static readonly IntPtr NativeFieldInfoPtr_renderTexture;

		// Token: 0x04002104 RID: 8452
		private static readonly IntPtr NativeMethodInfoPtr_IsNull_Public_Boolean_0;
	}
}
