using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x0200014A RID: 330
	public class Image : VisualElement
	{
		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06001115 RID: 4373 RVA: 0x000546A4 File Offset: 0x000528A4
		// (set) Token: 0x06001144 RID: 4420 RVA: 0x00055388 File Offset: 0x00053588
		public unsafe Texture image
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Image.NativeMethodInfoPtr_get_image_Public_get_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr3) : null;
			}
			set
			{
				bool flag = value != null && (this.m_Sprite != null || this.m_VectorImage != null);
				if (flag)
				{
					string text = ((this.m_Sprite != null) ? "sprite" : "vector image");
					Debug.LogWarning("Image object already has a background, removing " + text);
					this.m_Sprite = null;
					this.m_VectorImage = null;
				}
				this.m_ImageIsInline = value != null;
				bool flag2 = this.m_Image != value;
				if (flag2)
				{
					this.m_Image = value;
					base.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Repaint);
					bool flag3 = this.m_Image == null;
					if (flag3)
					{
						this.m_UV = new Rect(0f, 0f, 1f, 1f);
					}
				}
			}
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06001116 RID: 4374 RVA: 0x000546FC File Offset: 0x000528FC
		// (set) Token: 0x06001145 RID: 4421 RVA: 0x00055464 File Offset: 0x00053664
		public unsafe Sprite sprite
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Image.NativeMethodInfoPtr_get_sprite_Public_get_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr3) : null;
			}
			set
			{
				bool flag = value != null && (this.m_Image != null || this.m_VectorImage != null);
				if (flag)
				{
					string text = ((this.m_Image != null) ? "texture" : "vector image");
					Debug.LogWarning("Image object already has a background, removing " + text);
					this.m_Image = null;
					this.m_VectorImage = null;
				}
				this.m_ImageIsInline = value != null;
				bool flag2 = this.m_Sprite != value;
				if (flag2)
				{
					this.m_Sprite = value;
					base.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Repaint);
				}
			}
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06001117 RID: 4375 RVA: 0x00054754 File Offset: 0x00052954
		// (set) Token: 0x06001146 RID: 4422 RVA: 0x00055510 File Offset: 0x00053710
		public unsafe VectorImage vectorImage
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Image.NativeMethodInfoPtr_get_vectorImage_Public_get_VectorImage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VectorImage>(intPtr3) : null;
			}
			set
			{
				bool flag = value != null && (this.m_Image != null || this.m_Sprite != null);
				if (flag)
				{
					string text = ((this.m_Image != null) ? "texture" : "sprite");
					Debug.LogWarning("Image object already has a background, removing " + text);
					this.m_Image = null;
					this.m_Sprite = null;
				}
				this.m_ImageIsInline = value != null;
				bool flag2 = this.m_VectorImage != value;
				if (flag2)
				{
					this.m_VectorImage = value;
					base.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Repaint);
					bool flag3 = this.m_VectorImage == null;
					if (flag3)
					{
						this.m_UV = new Rect(0f, 0f, 1f, 1f);
					}
				}
			}
		}

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06001118 RID: 4376 RVA: 0x000547AC File Offset: 0x000529AC
		// (set) Token: 0x06001147 RID: 4423 RVA: 0x000555EC File Offset: 0x000537EC
		public unsafe Rect sourceRect
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640560, XrefRangeEnd = 640561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Image.NativeMethodInfoPtr_get_sourceRect_Public_get_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				bool flag = this.sprite != null;
				if (flag)
				{
					Debug.LogError("Cannot set sourceRect on a sprite image");
				}
				else
				{
					this.CalculateUV(value);
				}
			}
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x06001119 RID: 4377 RVA: 0x000547FC File Offset: 0x000529FC
		// (set) Token: 0x06001148 RID: 4424 RVA: 0x00055620 File Offset: 0x00053820
		public unsafe Rect uv
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Image.NativeMethodInfoPtr_get_uv_Public_get_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_UV = value;
			}
		}

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x0600111A RID: 4378 RVA: 0x0005484C File Offset: 0x00052A4C
		// (set) Token: 0x06001149 RID: 4425 RVA: 0x0005562A File Offset: 0x0005382A
		public unsafe ScaleMode scaleMode
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Image.NativeMethodInfoPtr_get_scaleMode_Public_get_ScaleMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_ScaleModeIsInline = true;
				this.SetScaleMode(value);
			}
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x0600111B RID: 4379 RVA: 0x0005489C File Offset: 0x00052A9C
		// (set) Token: 0x0600114A RID: 4426 RVA: 0x0005563C File Offset: 0x0005383C
		public unsafe Color tintColor
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Image.NativeMethodInfoPtr_get_tintColor_Public_get_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_TintColorIsInline = true;
				bool flag = this.m_TintColor != value;
				if (flag)
				{
					this.m_TintColor = value;
					base.IncrementVersion(VersionChangeType.Repaint);
				}
			}
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x000548EC File Offset: 0x00052AEC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640561, XrefRangeEnd = 640591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Image()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Image>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Image.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x00054938 File Offset: 0x00052B38
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 640597, RefRangeEnd = 640599, XrefRangeStart = 640591, XrefRangeEnd = 640597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 GetTextureDisplaySize(Texture texture)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(texture);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Image.NativeMethodInfoPtr_GetTextureDisplaySize_Private_Vector2_Texture_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x000549A0 File Offset: 0x00052BA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640599, XrefRangeEnd = 640608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 GetTextureDisplaySize(Sprite sprite)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sprite);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Image.NativeMethodInfoPtr_GetTextureDisplaySize_Private_Vector2_Sprite_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600111F RID: 4383 RVA: 0x00054A08 File Offset: 0x00052C08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640608, XrefRangeEnd = 640643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Vector2 DoMeasure(float desiredWidth, VisualElement.MeasureMode widthMode, float desiredHeight, VisualElement.MeasureMode heightMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref desiredWidth;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref widthMode;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref desiredHeight;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref heightMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), Image.NativeMethodInfoPtr_DoMeasure_FamOrAssem_Virtual_Vector2_Single_MeasureMode_Single_MeasureMode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001120 RID: 4384 RVA: 0x00054AB0 File Offset: 0x00052CB0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640643, XrefRangeEnd = 640684, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnGenerateVisualContent(MeshGenerationContext mgc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mgc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Image.NativeMethodInfoPtr_OnGenerateVisualContent_Private_Void_MeshGenerationContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001121 RID: 4385 RVA: 0x00054B0C File Offset: 0x00052D0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640684, XrefRangeEnd = 640726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnCustomStyleResolved(CustomStyleResolvedEvent e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Image.NativeMethodInfoPtr_OnCustomStyleResolved_Private_Void_CustomStyleResolvedEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001122 RID: 4386 RVA: 0x00054B68 File Offset: 0x00052D68
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640726, XrefRangeEnd = 640727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetScaleMode(ScaleMode mode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Image.NativeMethodInfoPtr_SetScaleMode_Private_Void_ScaleMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001123 RID: 4387 RVA: 0x00054BBC File Offset: 0x00052DBC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 640749, RefRangeEnd = 640751, XrefRangeStart = 640727, XrefRangeEnd = 640749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Rect GetSourceRect()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Image.NativeMethodInfoPtr_GetSourceRect_Private_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001124 RID: 4388 RVA: 0x00054C0C File Offset: 0x00052E0C
		// Note: this type is marked as 'beforefieldinit'.
		static Image()
		{
			Il2CppClassPointerStore<Image>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "Image");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Image>.NativeClassPtr);
			Image.NativeFieldInfoPtr_m_ScaleMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Image>.NativeClassPtr, "m_ScaleMode");
			Image.NativeFieldInfoPtr_m_Image = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Image>.NativeClassPtr, "m_Image");
			Image.NativeFieldInfoPtr_m_Sprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Image>.NativeClassPtr, "m_Sprite");
			Image.NativeFieldInfoPtr_m_VectorImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Image>.NativeClassPtr, "m_VectorImage");
			Image.NativeFieldInfoPtr_m_UV = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Image>.NativeClassPtr, "m_UV");
			Image.NativeFieldInfoPtr_m_TintColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Image>.NativeClassPtr, "m_TintColor");
			Image.NativeFieldInfoPtr_m_ImageIsInline = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Image>.NativeClassPtr, "m_ImageIsInline");
			Image.NativeFieldInfoPtr_m_ScaleModeIsInline = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Image>.NativeClassPtr, "m_ScaleModeIsInline");
			Image.NativeFieldInfoPtr_m_TintColorIsInline = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Image>.NativeClassPtr, "m_TintColorIsInline");
			Image.NativeFieldInfoPtr_ussClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Image>.NativeClassPtr, "ussClassName");
			Image.NativeFieldInfoPtr_s_ImageProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Image>.NativeClassPtr, "s_ImageProperty");
			Image.NativeFieldInfoPtr_s_SpriteProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Image>.NativeClassPtr, "s_SpriteProperty");
			Image.NativeFieldInfoPtr_s_VectorImageProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Image>.NativeClassPtr, "s_VectorImageProperty");
			Image.NativeFieldInfoPtr_s_ScaleModeProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Image>.NativeClassPtr, "s_ScaleModeProperty");
			Image.NativeFieldInfoPtr_s_TintColorProperty = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Image>.NativeClassPtr, "s_TintColorProperty");
			Image.NativeMethodInfoPtr_get_image_Public_get_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Image>.NativeClassPtr, 100665350);
			Image.NativeMethodInfoPtr_get_sprite_Public_get_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Image>.NativeClassPtr, 100665351);
			Image.NativeMethodInfoPtr_get_vectorImage_Public_get_VectorImage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Image>.NativeClassPtr, 100665352);
			Image.NativeMethodInfoPtr_get_sourceRect_Public_get_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Image>.NativeClassPtr, 100665353);
			Image.NativeMethodInfoPtr_get_uv_Public_get_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Image>.NativeClassPtr, 100665354);
			Image.NativeMethodInfoPtr_get_scaleMode_Public_get_ScaleMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Image>.NativeClassPtr, 100665355);
			Image.NativeMethodInfoPtr_get_tintColor_Public_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Image>.NativeClassPtr, 100665356);
			Image.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Image>.NativeClassPtr, 100665357);
			Image.NativeMethodInfoPtr_GetTextureDisplaySize_Private_Vector2_Texture_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Image>.NativeClassPtr, 100665358);
			Image.NativeMethodInfoPtr_GetTextureDisplaySize_Private_Vector2_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Image>.NativeClassPtr, 100665359);
			Image.NativeMethodInfoPtr_DoMeasure_FamOrAssem_Virtual_Vector2_Single_MeasureMode_Single_MeasureMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Image>.NativeClassPtr, 100665360);
			Image.NativeMethodInfoPtr_OnGenerateVisualContent_Private_Void_MeshGenerationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Image>.NativeClassPtr, 100665361);
			Image.NativeMethodInfoPtr_OnCustomStyleResolved_Private_Void_CustomStyleResolvedEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Image>.NativeClassPtr, 100665362);
			Image.NativeMethodInfoPtr_SetScaleMode_Private_Void_ScaleMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Image>.NativeClassPtr, 100665363);
			Image.NativeMethodInfoPtr_GetSourceRect_Private_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Image>.NativeClassPtr, 100665364);
		}

		// Token: 0x06001125 RID: 4389 RVA: 0x00003CDC File Offset: 0x00001EDC
		public Image(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x06001126 RID: 4390 RVA: 0x00054E94 File Offset: 0x00053094
		// (set) Token: 0x06001127 RID: 4391 RVA: 0x00054EBC File Offset: 0x000530BC
		public unsafe ScaleMode m_ScaleMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Image.NativeFieldInfoPtr_m_ScaleMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Image.NativeFieldInfoPtr_m_ScaleMode)) = value;
			}
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x06001128 RID: 4392 RVA: 0x00054EE0 File Offset: 0x000530E0
		// (set) Token: 0x06001129 RID: 4393 RVA: 0x00054F14 File Offset: 0x00053114
		public unsafe Texture m_Image
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Image.NativeFieldInfoPtr_m_Image);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Image.NativeFieldInfoPtr_m_Image), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x0600112A RID: 4394 RVA: 0x00054F3C File Offset: 0x0005313C
		// (set) Token: 0x0600112B RID: 4395 RVA: 0x00054F70 File Offset: 0x00053170
		public unsafe Sprite m_Sprite
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Image.NativeFieldInfoPtr_m_Sprite);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Image.NativeFieldInfoPtr_m_Sprite), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x0600112C RID: 4396 RVA: 0x00054F98 File Offset: 0x00053198
		// (set) Token: 0x0600112D RID: 4397 RVA: 0x00054FCC File Offset: 0x000531CC
		public unsafe VectorImage m_VectorImage
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Image.NativeFieldInfoPtr_m_VectorImage);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VectorImage>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Image.NativeFieldInfoPtr_m_VectorImage), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x0600112E RID: 4398 RVA: 0x00054FF4 File Offset: 0x000531F4
		// (set) Token: 0x0600112F RID: 4399 RVA: 0x0005501C File Offset: 0x0005321C
		public unsafe Rect m_UV
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Image.NativeFieldInfoPtr_m_UV);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Image.NativeFieldInfoPtr_m_UV)) = value;
			}
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06001130 RID: 4400 RVA: 0x00055040 File Offset: 0x00053240
		// (set) Token: 0x06001131 RID: 4401 RVA: 0x00055068 File Offset: 0x00053268
		public unsafe Color m_TintColor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Image.NativeFieldInfoPtr_m_TintColor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Image.NativeFieldInfoPtr_m_TintColor)) = value;
			}
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06001132 RID: 4402 RVA: 0x0005508C File Offset: 0x0005328C
		// (set) Token: 0x06001133 RID: 4403 RVA: 0x000550B4 File Offset: 0x000532B4
		public unsafe bool m_ImageIsInline
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Image.NativeFieldInfoPtr_m_ImageIsInline);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Image.NativeFieldInfoPtr_m_ImageIsInline)) = value;
			}
		}

		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x06001134 RID: 4404 RVA: 0x000550D8 File Offset: 0x000532D8
		// (set) Token: 0x06001135 RID: 4405 RVA: 0x00055100 File Offset: 0x00053300
		public unsafe bool m_ScaleModeIsInline
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Image.NativeFieldInfoPtr_m_ScaleModeIsInline);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Image.NativeFieldInfoPtr_m_ScaleModeIsInline)) = value;
			}
		}

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x06001136 RID: 4406 RVA: 0x00055124 File Offset: 0x00053324
		// (set) Token: 0x06001137 RID: 4407 RVA: 0x0005514C File Offset: 0x0005334C
		public unsafe bool m_TintColorIsInline
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Image.NativeFieldInfoPtr_m_TintColorIsInline);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Image.NativeFieldInfoPtr_m_TintColorIsInline)) = value;
			}
		}

		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x06001138 RID: 4408 RVA: 0x00055170 File Offset: 0x00053370
		// (set) Token: 0x06001139 RID: 4409 RVA: 0x00055190 File Offset: 0x00053390
		public unsafe static string ussClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(Image.NativeFieldInfoPtr_ussClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Image.NativeFieldInfoPtr_ussClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x0600113A RID: 4410 RVA: 0x000551A8 File Offset: 0x000533A8
		// (set) Token: 0x0600113B RID: 4411 RVA: 0x000551EB File Offset: 0x000533EB
		public unsafe static CustomStyleProperty<Texture2D> s_ImageProperty
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CustomStyleProperty<Texture2D>>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(Image.NativeFieldInfoPtr_s_ImageProperty, intPtr);
				return new CustomStyleProperty<Texture2D>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CustomStyleProperty<Texture2D>>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Image.NativeFieldInfoPtr_s_ImageProperty, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x0600113C RID: 4412 RVA: 0x00055208 File Offset: 0x00053408
		// (set) Token: 0x0600113D RID: 4413 RVA: 0x0005524B File Offset: 0x0005344B
		public unsafe static CustomStyleProperty<Sprite> s_SpriteProperty
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CustomStyleProperty<Sprite>>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(Image.NativeFieldInfoPtr_s_SpriteProperty, intPtr);
				return new CustomStyleProperty<Sprite>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CustomStyleProperty<Sprite>>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Image.NativeFieldInfoPtr_s_SpriteProperty, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x0600113E RID: 4414 RVA: 0x00055268 File Offset: 0x00053468
		// (set) Token: 0x0600113F RID: 4415 RVA: 0x000552AB File Offset: 0x000534AB
		public unsafe static CustomStyleProperty<VectorImage> s_VectorImageProperty
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CustomStyleProperty<VectorImage>>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(Image.NativeFieldInfoPtr_s_VectorImageProperty, intPtr);
				return new CustomStyleProperty<VectorImage>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CustomStyleProperty<VectorImage>>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Image.NativeFieldInfoPtr_s_VectorImageProperty, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06001140 RID: 4416 RVA: 0x000552C8 File Offset: 0x000534C8
		// (set) Token: 0x06001141 RID: 4417 RVA: 0x0005530B File Offset: 0x0005350B
		public unsafe static CustomStyleProperty<string> s_ScaleModeProperty
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CustomStyleProperty<string>>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(Image.NativeFieldInfoPtr_s_ScaleModeProperty, intPtr);
				return new CustomStyleProperty<string>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CustomStyleProperty<string>>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Image.NativeFieldInfoPtr_s_ScaleModeProperty, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06001142 RID: 4418 RVA: 0x00055328 File Offset: 0x00053528
		// (set) Token: 0x06001143 RID: 4419 RVA: 0x0005536B File Offset: 0x0005356B
		public unsafe static CustomStyleProperty<Color> s_TintColorProperty
		{
			get
			{
				IntPtr intPtr = stackalloc byte[(UIntPtr)IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CustomStyleProperty<Color>>.NativeClassPtr, (UIntPtr)0)];
				IL2CPP.il2cpp_field_static_get_value(Image.NativeFieldInfoPtr_s_TintColorProperty, intPtr);
				return new CustomStyleProperty<Color>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CustomStyleProperty<Color>>.NativeClassPtr, intPtr));
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(Image.NativeFieldInfoPtr_s_TintColorProperty, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value)));
			}
		}

		// Token: 0x0600114B RID: 4427 RVA: 0x00003789 File Offset: 0x00001989
		public void CalculateUV(Rect srcRect)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04000C21 RID: 3105
		private static readonly IntPtr NativeFieldInfoPtr_m_ScaleMode;

		// Token: 0x04000C22 RID: 3106
		private static readonly IntPtr NativeFieldInfoPtr_m_Image;

		// Token: 0x04000C23 RID: 3107
		private static readonly IntPtr NativeFieldInfoPtr_m_Sprite;

		// Token: 0x04000C24 RID: 3108
		private static readonly IntPtr NativeFieldInfoPtr_m_VectorImage;

		// Token: 0x04000C25 RID: 3109
		private static readonly IntPtr NativeFieldInfoPtr_m_UV;

		// Token: 0x04000C26 RID: 3110
		private static readonly IntPtr NativeFieldInfoPtr_m_TintColor;

		// Token: 0x04000C27 RID: 3111
		private static readonly IntPtr NativeFieldInfoPtr_m_ImageIsInline;

		// Token: 0x04000C28 RID: 3112
		private static readonly IntPtr NativeFieldInfoPtr_m_ScaleModeIsInline;

		// Token: 0x04000C29 RID: 3113
		private static readonly IntPtr NativeFieldInfoPtr_m_TintColorIsInline;

		// Token: 0x04000C2A RID: 3114
		private static readonly IntPtr NativeFieldInfoPtr_ussClassName;

		// Token: 0x04000C2B RID: 3115
		private static readonly IntPtr NativeFieldInfoPtr_s_ImageProperty;

		// Token: 0x04000C2C RID: 3116
		private static readonly IntPtr NativeFieldInfoPtr_s_SpriteProperty;

		// Token: 0x04000C2D RID: 3117
		private static readonly IntPtr NativeFieldInfoPtr_s_VectorImageProperty;

		// Token: 0x04000C2E RID: 3118
		private static readonly IntPtr NativeFieldInfoPtr_s_ScaleModeProperty;

		// Token: 0x04000C2F RID: 3119
		private static readonly IntPtr NativeFieldInfoPtr_s_TintColorProperty;

		// Token: 0x04000C30 RID: 3120
		private static readonly IntPtr NativeMethodInfoPtr_get_image_Public_get_Texture_0;

		// Token: 0x04000C31 RID: 3121
		private static readonly IntPtr NativeMethodInfoPtr_get_sprite_Public_get_Sprite_0;

		// Token: 0x04000C32 RID: 3122
		private static readonly IntPtr NativeMethodInfoPtr_get_vectorImage_Public_get_VectorImage_0;

		// Token: 0x04000C33 RID: 3123
		private static readonly IntPtr NativeMethodInfoPtr_get_sourceRect_Public_get_Rect_0;

		// Token: 0x04000C34 RID: 3124
		private static readonly IntPtr NativeMethodInfoPtr_get_uv_Public_get_Rect_0;

		// Token: 0x04000C35 RID: 3125
		private static readonly IntPtr NativeMethodInfoPtr_get_scaleMode_Public_get_ScaleMode_0;

		// Token: 0x04000C36 RID: 3126
		private static readonly IntPtr NativeMethodInfoPtr_get_tintColor_Public_get_Color_0;

		// Token: 0x04000C37 RID: 3127
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000C38 RID: 3128
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureDisplaySize_Private_Vector2_Texture_0;

		// Token: 0x04000C39 RID: 3129
		private static readonly IntPtr NativeMethodInfoPtr_GetTextureDisplaySize_Private_Vector2_Sprite_0;

		// Token: 0x04000C3A RID: 3130
		private static readonly IntPtr NativeMethodInfoPtr_DoMeasure_FamOrAssem_Virtual_Vector2_Single_MeasureMode_Single_MeasureMode_0;

		// Token: 0x04000C3B RID: 3131
		private static readonly IntPtr NativeMethodInfoPtr_OnGenerateVisualContent_Private_Void_MeshGenerationContext_0;

		// Token: 0x04000C3C RID: 3132
		private static readonly IntPtr NativeMethodInfoPtr_OnCustomStyleResolved_Private_Void_CustomStyleResolvedEvent_0;

		// Token: 0x04000C3D RID: 3133
		private static readonly IntPtr NativeMethodInfoPtr_SetScaleMode_Private_Void_ScaleMode_0;

		// Token: 0x04000C3E RID: 3134
		private static readonly IntPtr NativeMethodInfoPtr_GetSourceRect_Private_Rect_0;

		// Token: 0x0200014B RID: 331
		public new class UxmlFactory : UxmlFactory<Image, Image.UxmlTraits>
		{
			// Token: 0x0600114C RID: 4428 RVA: 0x00055678 File Offset: 0x00053878
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 640558, RefRangeEnd = 640559, XrefRangeStart = 640555, XrefRangeEnd = 640558, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlFactory()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Image.UxmlFactory>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Image.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600114D RID: 4429 RVA: 0x000556C3 File Offset: 0x000538C3
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlFactory()
			{
				Il2CppClassPointerStore<Image.UxmlFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Image>.NativeClassPtr, "UxmlFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Image.UxmlFactory>.NativeClassPtr);
				Image.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Image.UxmlFactory>.NativeClassPtr, 100665366);
			}

			// Token: 0x0600114E RID: 4430 RVA: 0x000556F7 File Offset: 0x000538F7
			public UxmlFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000C3F RID: 3135
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200014C RID: 332
		public new class UxmlTraits : VisualElement.UxmlTraits
		{
			// Token: 0x0600114F RID: 4431 RVA: 0x00055700 File Offset: 0x00053900
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640559, XrefRangeEnd = 640560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlTraits()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Image.UxmlTraits>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Image.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001150 RID: 4432 RVA: 0x0005574B File Offset: 0x0005394B
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlTraits()
			{
				Il2CppClassPointerStore<Image.UxmlTraits>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Image>.NativeClassPtr, "UxmlTraits");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Image.UxmlTraits>.NativeClassPtr);
				Image.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Image.UxmlTraits>.NativeClassPtr, 100665367);
			}

			// Token: 0x06001151 RID: 4433 RVA: 0x00003F6B File Offset: 0x0000216B
			public UxmlTraits(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x04000C40 RID: 3136
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0200014D RID: 333
			public sealed class <get_uxmlChildElementsDescription>d__1
			{
			}
		}
	}
}
