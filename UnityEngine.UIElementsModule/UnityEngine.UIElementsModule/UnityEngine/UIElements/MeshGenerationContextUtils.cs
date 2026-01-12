using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000255 RID: 597
	public static class MeshGenerationContextUtils : Object
	{
		// Token: 0x06001E87 RID: 7815 RVA: 0x0008FC7C File Offset: 0x0008DE7C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 654251, RefRangeEnd = 654257, XrefRangeStart = 654248, XrefRangeEnd = 654251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Rectangle(this MeshGenerationContext mgc, MeshGenerationContextUtils.RectangleParams rectParams)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mgc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(rectParams));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGenerationContextUtils.NativeMethodInfoPtr_Rectangle_Public_Static_Void_MeshGenerationContext_RectangleParams_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E88 RID: 7816 RVA: 0x0008FCE4 File Offset: 0x0008DEE4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 654261, RefRangeEnd = 654264, XrefRangeStart = 654257, XrefRangeEnd = 654261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Text(this MeshGenerationContext mgc, MeshGenerationContextUtils.TextParams textParams, ITextHandle handle, float pixelsPerPoint)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mgc);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(textParams));
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(handle);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pixelsPerPoint;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGenerationContextUtils.NativeMethodInfoPtr_Text_Public_Static_Void_MeshGenerationContext_TextParams_ITextHandle_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E89 RID: 7817 RVA: 0x0008FD78 File Offset: 0x0008DF78
		[CallerCount(0)]
		public unsafe static Vector2 ConvertBorderRadiusPercentToPoints(Vector2 borderRectSize, Length length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref borderRectSize;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGenerationContextUtils.NativeMethodInfoPtr_ConvertBorderRadiusPercentToPoints_Private_Static_Vector2_Vector2_Length_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001E8A RID: 7818 RVA: 0x0008FDE0 File Offset: 0x0008DFE0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 654275, RefRangeEnd = 654279, XrefRangeStart = 654264, XrefRangeEnd = 654275, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetVisualElementRadii(VisualElement ve, out Vector2 topLeft, out Vector2 bottomLeft, out Vector2 topRight, out Vector2 bottomRight)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &topLeft;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &bottomLeft;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &topRight;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &bottomRight;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGenerationContextUtils.NativeMethodInfoPtr_GetVisualElementRadii_Public_Static_Void_VisualElement_byref_Vector2_byref_Vector2_byref_Vector2_byref_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E8B RID: 7819 RVA: 0x0008FE7C File Offset: 0x0008E07C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 654299, RefRangeEnd = 654301, XrefRangeStart = 654279, XrefRangeEnd = 654299, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void AdjustBackgroundSizeForBorders(VisualElement visualElement, ref MeshGenerationContextUtils.RectangleParams rectParams)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(visualElement);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(rectParams);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGenerationContextUtils.NativeMethodInfoPtr_AdjustBackgroundSizeForBorders_Public_Static_Void_VisualElement_byref_RectangleParams_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001E8C RID: 7820 RVA: 0x0008FEE0 File Offset: 0x0008E0E0
		// Note: this type is marked as 'beforefieldinit'.
		static MeshGenerationContextUtils()
		{
			Il2CppClassPointerStore<MeshGenerationContextUtils>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "MeshGenerationContextUtils");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MeshGenerationContextUtils>.NativeClassPtr);
			MeshGenerationContextUtils.NativeMethodInfoPtr_Rectangle_Public_Static_Void_MeshGenerationContext_RectangleParams_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGenerationContextUtils>.NativeClassPtr, 100666848);
			MeshGenerationContextUtils.NativeMethodInfoPtr_Text_Public_Static_Void_MeshGenerationContext_TextParams_ITextHandle_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGenerationContextUtils>.NativeClassPtr, 100666849);
			MeshGenerationContextUtils.NativeMethodInfoPtr_ConvertBorderRadiusPercentToPoints_Private_Static_Vector2_Vector2_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGenerationContextUtils>.NativeClassPtr, 100666850);
			MeshGenerationContextUtils.NativeMethodInfoPtr_GetVisualElementRadii_Public_Static_Void_VisualElement_byref_Vector2_byref_Vector2_byref_Vector2_byref_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGenerationContextUtils>.NativeClassPtr, 100666851);
			MeshGenerationContextUtils.NativeMethodInfoPtr_AdjustBackgroundSizeForBorders_Public_Static_Void_VisualElement_byref_RectangleParams_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGenerationContextUtils>.NativeClassPtr, 100666852);
		}

		// Token: 0x06001E8D RID: 7821 RVA: 0x000022B4 File Offset: 0x000004B4
		public MeshGenerationContextUtils(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001E8E RID: 7822 RVA: 0x0008FF74 File Offset: 0x0008E174
		public static void Border(MeshGenerationContext mgc, MeshGenerationContextUtils.BorderParams borderParams)
		{
			mgc.painter.DrawBorder(borderParams);
		}

		// Token: 0x04001503 RID: 5379
		private static readonly IntPtr NativeMethodInfoPtr_Rectangle_Public_Static_Void_MeshGenerationContext_RectangleParams_0;

		// Token: 0x04001504 RID: 5380
		private static readonly IntPtr NativeMethodInfoPtr_Text_Public_Static_Void_MeshGenerationContext_TextParams_ITextHandle_Single_0;

		// Token: 0x04001505 RID: 5381
		private static readonly IntPtr NativeMethodInfoPtr_ConvertBorderRadiusPercentToPoints_Private_Static_Vector2_Vector2_Length_0;

		// Token: 0x04001506 RID: 5382
		private static readonly IntPtr NativeMethodInfoPtr_GetVisualElementRadii_Public_Static_Void_VisualElement_byref_Vector2_byref_Vector2_byref_Vector2_byref_Vector2_0;

		// Token: 0x04001507 RID: 5383
		private static readonly IntPtr NativeMethodInfoPtr_AdjustBackgroundSizeForBorders_Public_Static_Void_VisualElement_byref_RectangleParams_0;

		// Token: 0x02000256 RID: 598
		public sealed class BorderParams : ValueType
		{
			// Token: 0x06001E8F RID: 7823 RVA: 0x0008FF84 File Offset: 0x0008E184
			// Note: this type is marked as 'beforefieldinit'.
			static BorderParams()
			{
				Il2CppClassPointerStore<MeshGenerationContextUtils.BorderParams>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MeshGenerationContextUtils>.NativeClassPtr, "BorderParams");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MeshGenerationContextUtils.BorderParams>.NativeClassPtr);
				MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_rect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.BorderParams>.NativeClassPtr, "rect");
				MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_playmodeTintColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.BorderParams>.NativeClassPtr, "playmodeTintColor");
				MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_leftColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.BorderParams>.NativeClassPtr, "leftColor");
				MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_topColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.BorderParams>.NativeClassPtr, "topColor");
				MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_rightColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.BorderParams>.NativeClassPtr, "rightColor");
				MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_bottomColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.BorderParams>.NativeClassPtr, "bottomColor");
				MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_leftWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.BorderParams>.NativeClassPtr, "leftWidth");
				MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_topWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.BorderParams>.NativeClassPtr, "topWidth");
				MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_rightWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.BorderParams>.NativeClassPtr, "rightWidth");
				MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_bottomWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.BorderParams>.NativeClassPtr, "bottomWidth");
				MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_topLeftRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.BorderParams>.NativeClassPtr, "topLeftRadius");
				MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_topRightRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.BorderParams>.NativeClassPtr, "topRightRadius");
				MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_bottomRightRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.BorderParams>.NativeClassPtr, "bottomRightRadius");
				MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_bottomLeftRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.BorderParams>.NativeClassPtr, "bottomLeftRadius");
				MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_material = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.BorderParams>.NativeClassPtr, "material");
				MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_leftColorPage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.BorderParams>.NativeClassPtr, "leftColorPage");
				MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_topColorPage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.BorderParams>.NativeClassPtr, "topColorPage");
				MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_rightColorPage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.BorderParams>.NativeClassPtr, "rightColorPage");
				MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_bottomColorPage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.BorderParams>.NativeClassPtr, "bottomColorPage");
			}

			// Token: 0x06001E90 RID: 7824 RVA: 0x0000679C File Offset: 0x0000499C
			public BorderParams(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001E91 RID: 7825 RVA: 0x0009012B File Offset: 0x0008E32B
			public BorderParams()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MeshGenerationContextUtils.BorderParams>.NativeClassPtr))
			{
			}

			// Token: 0x17000942 RID: 2370
			// (get) Token: 0x06001E92 RID: 7826 RVA: 0x00090140 File Offset: 0x0008E340
			// (set) Token: 0x06001E93 RID: 7827 RVA: 0x00090168 File Offset: 0x0008E368
			public unsafe Rect rect
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_rect);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_rect)) = value;
				}
			}

			// Token: 0x17000943 RID: 2371
			// (get) Token: 0x06001E94 RID: 7828 RVA: 0x0009018C File Offset: 0x0008E38C
			// (set) Token: 0x06001E95 RID: 7829 RVA: 0x000901B4 File Offset: 0x0008E3B4
			public unsafe Color playmodeTintColor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_playmodeTintColor);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_playmodeTintColor)) = value;
				}
			}

			// Token: 0x17000944 RID: 2372
			// (get) Token: 0x06001E96 RID: 7830 RVA: 0x000901D8 File Offset: 0x0008E3D8
			// (set) Token: 0x06001E97 RID: 7831 RVA: 0x00090200 File Offset: 0x0008E400
			public unsafe Color leftColor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_leftColor);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_leftColor)) = value;
				}
			}

			// Token: 0x17000945 RID: 2373
			// (get) Token: 0x06001E98 RID: 7832 RVA: 0x00090224 File Offset: 0x0008E424
			// (set) Token: 0x06001E99 RID: 7833 RVA: 0x0009024C File Offset: 0x0008E44C
			public unsafe Color topColor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_topColor);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_topColor)) = value;
				}
			}

			// Token: 0x17000946 RID: 2374
			// (get) Token: 0x06001E9A RID: 7834 RVA: 0x00090270 File Offset: 0x0008E470
			// (set) Token: 0x06001E9B RID: 7835 RVA: 0x00090298 File Offset: 0x0008E498
			public unsafe Color rightColor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_rightColor);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_rightColor)) = value;
				}
			}

			// Token: 0x17000947 RID: 2375
			// (get) Token: 0x06001E9C RID: 7836 RVA: 0x000902BC File Offset: 0x0008E4BC
			// (set) Token: 0x06001E9D RID: 7837 RVA: 0x000902E4 File Offset: 0x0008E4E4
			public unsafe Color bottomColor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_bottomColor);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_bottomColor)) = value;
				}
			}

			// Token: 0x17000948 RID: 2376
			// (get) Token: 0x06001E9E RID: 7838 RVA: 0x00090308 File Offset: 0x0008E508
			// (set) Token: 0x06001E9F RID: 7839 RVA: 0x00090330 File Offset: 0x0008E530
			public unsafe float leftWidth
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_leftWidth);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_leftWidth)) = value;
				}
			}

			// Token: 0x17000949 RID: 2377
			// (get) Token: 0x06001EA0 RID: 7840 RVA: 0x00090354 File Offset: 0x0008E554
			// (set) Token: 0x06001EA1 RID: 7841 RVA: 0x0009037C File Offset: 0x0008E57C
			public unsafe float topWidth
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_topWidth);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_topWidth)) = value;
				}
			}

			// Token: 0x1700094A RID: 2378
			// (get) Token: 0x06001EA2 RID: 7842 RVA: 0x000903A0 File Offset: 0x0008E5A0
			// (set) Token: 0x06001EA3 RID: 7843 RVA: 0x000903C8 File Offset: 0x0008E5C8
			public unsafe float rightWidth
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_rightWidth);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_rightWidth)) = value;
				}
			}

			// Token: 0x1700094B RID: 2379
			// (get) Token: 0x06001EA4 RID: 7844 RVA: 0x000903EC File Offset: 0x0008E5EC
			// (set) Token: 0x06001EA5 RID: 7845 RVA: 0x00090414 File Offset: 0x0008E614
			public unsafe float bottomWidth
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_bottomWidth);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_bottomWidth)) = value;
				}
			}

			// Token: 0x1700094C RID: 2380
			// (get) Token: 0x06001EA6 RID: 7846 RVA: 0x00090438 File Offset: 0x0008E638
			// (set) Token: 0x06001EA7 RID: 7847 RVA: 0x00090460 File Offset: 0x0008E660
			public unsafe Vector2 topLeftRadius
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_topLeftRadius);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_topLeftRadius)) = value;
				}
			}

			// Token: 0x1700094D RID: 2381
			// (get) Token: 0x06001EA8 RID: 7848 RVA: 0x00090484 File Offset: 0x0008E684
			// (set) Token: 0x06001EA9 RID: 7849 RVA: 0x000904AC File Offset: 0x0008E6AC
			public unsafe Vector2 topRightRadius
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_topRightRadius);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_topRightRadius)) = value;
				}
			}

			// Token: 0x1700094E RID: 2382
			// (get) Token: 0x06001EAA RID: 7850 RVA: 0x000904D0 File Offset: 0x0008E6D0
			// (set) Token: 0x06001EAB RID: 7851 RVA: 0x000904F8 File Offset: 0x0008E6F8
			public unsafe Vector2 bottomRightRadius
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_bottomRightRadius);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_bottomRightRadius)) = value;
				}
			}

			// Token: 0x1700094F RID: 2383
			// (get) Token: 0x06001EAC RID: 7852 RVA: 0x0009051C File Offset: 0x0008E71C
			// (set) Token: 0x06001EAD RID: 7853 RVA: 0x00090544 File Offset: 0x0008E744
			public unsafe Vector2 bottomLeftRadius
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_bottomLeftRadius);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_bottomLeftRadius)) = value;
				}
			}

			// Token: 0x17000950 RID: 2384
			// (get) Token: 0x06001EAE RID: 7854 RVA: 0x00090568 File Offset: 0x0008E768
			// (set) Token: 0x06001EAF RID: 7855 RVA: 0x0009059C File Offset: 0x0008E79C
			public unsafe Material material
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_material);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_material), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000951 RID: 2385
			// (get) Token: 0x06001EB0 RID: 7856 RVA: 0x000905C4 File Offset: 0x0008E7C4
			// (set) Token: 0x06001EB1 RID: 7857 RVA: 0x000905EC File Offset: 0x0008E7EC
			public unsafe ColorPage leftColorPage
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_leftColorPage);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_leftColorPage)) = value;
				}
			}

			// Token: 0x17000952 RID: 2386
			// (get) Token: 0x06001EB2 RID: 7858 RVA: 0x00090610 File Offset: 0x0008E810
			// (set) Token: 0x06001EB3 RID: 7859 RVA: 0x00090638 File Offset: 0x0008E838
			public unsafe ColorPage topColorPage
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_topColorPage);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_topColorPage)) = value;
				}
			}

			// Token: 0x17000953 RID: 2387
			// (get) Token: 0x06001EB4 RID: 7860 RVA: 0x0009065C File Offset: 0x0008E85C
			// (set) Token: 0x06001EB5 RID: 7861 RVA: 0x00090684 File Offset: 0x0008E884
			public unsafe ColorPage rightColorPage
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_rightColorPage);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_rightColorPage)) = value;
				}
			}

			// Token: 0x17000954 RID: 2388
			// (get) Token: 0x06001EB6 RID: 7862 RVA: 0x000906A8 File Offset: 0x0008E8A8
			// (set) Token: 0x06001EB7 RID: 7863 RVA: 0x000906D0 File Offset: 0x0008E8D0
			public unsafe ColorPage bottomColorPage
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_bottomColorPage);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.BorderParams.NativeFieldInfoPtr_bottomColorPage)) = value;
				}
			}

			// Token: 0x04001508 RID: 5384
			private static readonly IntPtr NativeFieldInfoPtr_rect;

			// Token: 0x04001509 RID: 5385
			private static readonly IntPtr NativeFieldInfoPtr_playmodeTintColor;

			// Token: 0x0400150A RID: 5386
			private static readonly IntPtr NativeFieldInfoPtr_leftColor;

			// Token: 0x0400150B RID: 5387
			private static readonly IntPtr NativeFieldInfoPtr_topColor;

			// Token: 0x0400150C RID: 5388
			private static readonly IntPtr NativeFieldInfoPtr_rightColor;

			// Token: 0x0400150D RID: 5389
			private static readonly IntPtr NativeFieldInfoPtr_bottomColor;

			// Token: 0x0400150E RID: 5390
			private static readonly IntPtr NativeFieldInfoPtr_leftWidth;

			// Token: 0x0400150F RID: 5391
			private static readonly IntPtr NativeFieldInfoPtr_topWidth;

			// Token: 0x04001510 RID: 5392
			private static readonly IntPtr NativeFieldInfoPtr_rightWidth;

			// Token: 0x04001511 RID: 5393
			private static readonly IntPtr NativeFieldInfoPtr_bottomWidth;

			// Token: 0x04001512 RID: 5394
			private static readonly IntPtr NativeFieldInfoPtr_topLeftRadius;

			// Token: 0x04001513 RID: 5395
			private static readonly IntPtr NativeFieldInfoPtr_topRightRadius;

			// Token: 0x04001514 RID: 5396
			private static readonly IntPtr NativeFieldInfoPtr_bottomRightRadius;

			// Token: 0x04001515 RID: 5397
			private static readonly IntPtr NativeFieldInfoPtr_bottomLeftRadius;

			// Token: 0x04001516 RID: 5398
			private static readonly IntPtr NativeFieldInfoPtr_material;

			// Token: 0x04001517 RID: 5399
			private static readonly IntPtr NativeFieldInfoPtr_leftColorPage;

			// Token: 0x04001518 RID: 5400
			private static readonly IntPtr NativeFieldInfoPtr_topColorPage;

			// Token: 0x04001519 RID: 5401
			private static readonly IntPtr NativeFieldInfoPtr_rightColorPage;

			// Token: 0x0400151A RID: 5402
			private static readonly IntPtr NativeFieldInfoPtr_bottomColorPage;
		}

		// Token: 0x02000257 RID: 599
		public sealed class RectangleParams : ValueType
		{
			// Token: 0x06001EB8 RID: 7864 RVA: 0x000906F4 File Offset: 0x0008E8F4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 653932, RefRangeEnd = 653933, XrefRangeStart = 653903, XrefRangeEnd = 653932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void AdjustUVsForScaleMode(Rect rect, Rect uv, Texture texture, ScaleMode scaleMode, out Rect rectOut, out Rect uvOut)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref rect;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref uv;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleMode;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rectOut;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &uvOut;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGenerationContextUtils.RectangleParams.NativeMethodInfoPtr_AdjustUVsForScaleMode_Private_Static_Void_Rect_Rect_Texture_ScaleMode_byref_Rect_byref_Rect_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001EB9 RID: 7865 RVA: 0x000907A0 File Offset: 0x0008E9A0
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 654032, RefRangeEnd = 654033, XrefRangeStart = 653933, XrefRangeEnd = 654032, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static void AdjustSpriteUVsForScaleMode(Rect containerRect, Rect srcRect, Rect spriteGeomRect, Sprite sprite, ScaleMode scaleMode, out Rect rectOut, out Rect uvOut)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref containerRect;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref srcRect;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref spriteGeomRect;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sprite);
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleMode;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &rectOut;
				ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &uvOut;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGenerationContextUtils.RectangleParams.NativeMethodInfoPtr_AdjustSpriteUVsForScaleMode_Private_Static_Void_Rect_Rect_Rect_Sprite_ScaleMode_byref_Rect_byref_Rect_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06001EBA RID: 7866 RVA: 0x00090860 File Offset: 0x0008EA60
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 654033, XrefRangeEnd = 654044, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static Rect RectIntersection(Rect a, Rect b)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref a;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref b;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGenerationContextUtils.RectangleParams.NativeMethodInfoPtr_RectIntersection_Private_Static_Rect_Rect_Rect_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001EBB RID: 7867 RVA: 0x000908C8 File Offset: 0x0008EAC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 654044, XrefRangeEnd = 654047, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static Rect ComputeGeomRect(Sprite sprite)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sprite);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGenerationContextUtils.RectangleParams.NativeMethodInfoPtr_ComputeGeomRect_Private_Static_Rect_Sprite_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001EBC RID: 7868 RVA: 0x00090920 File Offset: 0x0008EB20
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 654047, XrefRangeEnd = 654050, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static Rect ComputeUVRect(Sprite sprite)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(sprite);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGenerationContextUtils.RectangleParams.NativeMethodInfoPtr_ComputeUVRect_Private_Static_Rect_Sprite_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001EBD RID: 7869 RVA: 0x00090978 File Offset: 0x0008EB78
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 654065, RefRangeEnd = 654066, XrefRangeStart = 654050, XrefRangeEnd = 654065, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static Rect ApplyPackingRotation(Rect uv, SpritePackingRotation rotation)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref uv;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref rotation;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGenerationContextUtils.RectangleParams.NativeMethodInfoPtr_ApplyPackingRotation_Private_Static_Rect_Rect_SpritePackingRotation_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001EBE RID: 7870 RVA: 0x000909E0 File Offset: 0x0008EBE0
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 654074, RefRangeEnd = 654076, XrefRangeStart = 654066, XrefRangeEnd = 654074, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static MeshGenerationContextUtils.RectangleParams MakeTextured(Rect rect, Rect uv, Texture texture, ScaleMode scaleMode, ContextType panelContext)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref rect;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref uv;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(texture);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleMode;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref panelContext;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGenerationContextUtils.RectangleParams.NativeMethodInfoPtr_MakeTextured_Public_Static_RectangleParams_Rect_Rect_Texture_ScaleMode_ContextType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new MeshGenerationContextUtils.RectangleParams(intPtr);
			}

			// Token: 0x06001EBF RID: 7871 RVA: 0x00090A80 File Offset: 0x0008EC80
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 654153, RefRangeEnd = 654155, XrefRangeStart = 654076, XrefRangeEnd = 654153, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static MeshGenerationContextUtils.RectangleParams MakeSprite(Rect containerRect, Rect subRect, Sprite sprite, ScaleMode scaleMode, ContextType panelContext, bool hasRadius, ref Vector4 slices)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref containerRect;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref subRect;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(sprite);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleMode;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref panelContext;
				ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hasRadius;
				ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &slices;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGenerationContextUtils.RectangleParams.NativeMethodInfoPtr_MakeSprite_Public_Static_RectangleParams_Rect_Rect_Sprite_ScaleMode_ContextType_Boolean_byref_Vector4_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new MeshGenerationContextUtils.RectangleParams(intPtr);
			}

			// Token: 0x06001EC0 RID: 7872 RVA: 0x00090B48 File Offset: 0x0008ED48
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 654162, RefRangeEnd = 654164, XrefRangeStart = 654155, XrefRangeEnd = 654162, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static MeshGenerationContextUtils.RectangleParams MakeVectorTextured(Rect rect, Rect uv, VectorImage vectorImage, ScaleMode scaleMode, ContextType panelContext)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref rect;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref uv;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(vectorImage);
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaleMode;
				ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref panelContext;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGenerationContextUtils.RectangleParams.NativeMethodInfoPtr_MakeVectorTextured_Public_Static_RectangleParams_Rect_Rect_VectorImage_ScaleMode_ContextType_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new MeshGenerationContextUtils.RectangleParams(intPtr);
			}

			// Token: 0x06001EC1 RID: 7873 RVA: 0x00090BE8 File Offset: 0x0008EDE8
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 654164, RefRangeEnd = 654167, XrefRangeStart = 654164, XrefRangeEnd = 654164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool HasRadius(float epsilon)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref epsilon;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGenerationContextUtils.RectangleParams.NativeMethodInfoPtr_HasRadius_Internal_Boolean_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06001EC2 RID: 7874 RVA: 0x00090C50 File Offset: 0x0008EE50
			// Note: this type is marked as 'beforefieldinit'.
			static RectangleParams()
			{
				Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MeshGenerationContextUtils>.NativeClassPtr, "RectangleParams");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr);
				MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_rect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, "rect");
				MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_uv = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, "uv");
				MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, "color");
				MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_texture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, "texture");
				MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_sprite = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, "sprite");
				MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_vectorImage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, "vectorImage");
				MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_material = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, "material");
				MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_scaleMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, "scaleMode");
				MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_playmodeTintColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, "playmodeTintColor");
				MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_topLeftRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, "topLeftRadius");
				MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_topRightRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, "topRightRadius");
				MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_bottomRightRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, "bottomRightRadius");
				MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_bottomLeftRadius = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, "bottomLeftRadius");
				MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_leftSlice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, "leftSlice");
				MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_topSlice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, "topSlice");
				MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_rightSlice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, "rightSlice");
				MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_bottomSlice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, "bottomSlice");
				MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_sliceScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, "sliceScale");
				MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_spriteGeomRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, "spriteGeomRect");
				MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_rectInset = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, "rectInset");
				MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_colorPage = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, "colorPage");
				MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_meshFlags = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, "meshFlags");
				MeshGenerationContextUtils.RectangleParams.NativeMethodInfoPtr_AdjustUVsForScaleMode_Private_Static_Void_Rect_Rect_Texture_ScaleMode_byref_Rect_byref_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, 100666853);
				MeshGenerationContextUtils.RectangleParams.NativeMethodInfoPtr_AdjustSpriteUVsForScaleMode_Private_Static_Void_Rect_Rect_Rect_Sprite_ScaleMode_byref_Rect_byref_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, 100666854);
				MeshGenerationContextUtils.RectangleParams.NativeMethodInfoPtr_RectIntersection_Private_Static_Rect_Rect_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, 100666855);
				MeshGenerationContextUtils.RectangleParams.NativeMethodInfoPtr_ComputeGeomRect_Private_Static_Rect_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, 100666856);
				MeshGenerationContextUtils.RectangleParams.NativeMethodInfoPtr_ComputeUVRect_Private_Static_Rect_Sprite_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, 100666857);
				MeshGenerationContextUtils.RectangleParams.NativeMethodInfoPtr_ApplyPackingRotation_Private_Static_Rect_Rect_SpritePackingRotation_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, 100666858);
				MeshGenerationContextUtils.RectangleParams.NativeMethodInfoPtr_MakeTextured_Public_Static_RectangleParams_Rect_Rect_Texture_ScaleMode_ContextType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, 100666859);
				MeshGenerationContextUtils.RectangleParams.NativeMethodInfoPtr_MakeSprite_Public_Static_RectangleParams_Rect_Rect_Sprite_ScaleMode_ContextType_Boolean_byref_Vector4_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, 100666860);
				MeshGenerationContextUtils.RectangleParams.NativeMethodInfoPtr_MakeVectorTextured_Public_Static_RectangleParams_Rect_Rect_VectorImage_ScaleMode_ContextType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, 100666861);
				MeshGenerationContextUtils.RectangleParams.NativeMethodInfoPtr_HasRadius_Internal_Boolean_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr, 100666862);
			}

			// Token: 0x06001EC3 RID: 7875 RVA: 0x0000679C File Offset: 0x0000499C
			public RectangleParams(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001EC4 RID: 7876 RVA: 0x00090EFB File Offset: 0x0008F0FB
			public RectangleParams()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MeshGenerationContextUtils.RectangleParams>.NativeClassPtr))
			{
			}

			// Token: 0x17000955 RID: 2389
			// (get) Token: 0x06001EC5 RID: 7877 RVA: 0x00090F10 File Offset: 0x0008F110
			// (set) Token: 0x06001EC6 RID: 7878 RVA: 0x00090F38 File Offset: 0x0008F138
			public unsafe Rect rect
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_rect);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_rect)) = value;
				}
			}

			// Token: 0x17000956 RID: 2390
			// (get) Token: 0x06001EC7 RID: 7879 RVA: 0x00090F5C File Offset: 0x0008F15C
			// (set) Token: 0x06001EC8 RID: 7880 RVA: 0x00090F84 File Offset: 0x0008F184
			public unsafe Rect uv
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_uv);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_uv)) = value;
				}
			}

			// Token: 0x17000957 RID: 2391
			// (get) Token: 0x06001EC9 RID: 7881 RVA: 0x00090FA8 File Offset: 0x0008F1A8
			// (set) Token: 0x06001ECA RID: 7882 RVA: 0x00090FD0 File Offset: 0x0008F1D0
			public unsafe Color color
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_color);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_color)) = value;
				}
			}

			// Token: 0x17000958 RID: 2392
			// (get) Token: 0x06001ECB RID: 7883 RVA: 0x00090FF4 File Offset: 0x0008F1F4
			// (set) Token: 0x06001ECC RID: 7884 RVA: 0x00091028 File Offset: 0x0008F228
			public unsafe Texture texture
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_texture);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Texture>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_texture), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000959 RID: 2393
			// (get) Token: 0x06001ECD RID: 7885 RVA: 0x00091050 File Offset: 0x0008F250
			// (set) Token: 0x06001ECE RID: 7886 RVA: 0x00091084 File Offset: 0x0008F284
			public unsafe Sprite sprite
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_sprite);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Sprite>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_sprite), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700095A RID: 2394
			// (get) Token: 0x06001ECF RID: 7887 RVA: 0x000910AC File Offset: 0x0008F2AC
			// (set) Token: 0x06001ED0 RID: 7888 RVA: 0x000910E0 File Offset: 0x0008F2E0
			public unsafe VectorImage vectorImage
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_vectorImage);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<VectorImage>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_vectorImage), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700095B RID: 2395
			// (get) Token: 0x06001ED1 RID: 7889 RVA: 0x00091108 File Offset: 0x0008F308
			// (set) Token: 0x06001ED2 RID: 7890 RVA: 0x0009113C File Offset: 0x0008F33C
			public unsafe Material material
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_material);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_material), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700095C RID: 2396
			// (get) Token: 0x06001ED3 RID: 7891 RVA: 0x00091164 File Offset: 0x0008F364
			// (set) Token: 0x06001ED4 RID: 7892 RVA: 0x0009118C File Offset: 0x0008F38C
			public unsafe ScaleMode scaleMode
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_scaleMode);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_scaleMode)) = value;
				}
			}

			// Token: 0x1700095D RID: 2397
			// (get) Token: 0x06001ED5 RID: 7893 RVA: 0x000911B0 File Offset: 0x0008F3B0
			// (set) Token: 0x06001ED6 RID: 7894 RVA: 0x000911D8 File Offset: 0x0008F3D8
			public unsafe Color playmodeTintColor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_playmodeTintColor);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_playmodeTintColor)) = value;
				}
			}

			// Token: 0x1700095E RID: 2398
			// (get) Token: 0x06001ED7 RID: 7895 RVA: 0x000911FC File Offset: 0x0008F3FC
			// (set) Token: 0x06001ED8 RID: 7896 RVA: 0x00091224 File Offset: 0x0008F424
			public unsafe Vector2 topLeftRadius
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_topLeftRadius);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_topLeftRadius)) = value;
				}
			}

			// Token: 0x1700095F RID: 2399
			// (get) Token: 0x06001ED9 RID: 7897 RVA: 0x00091248 File Offset: 0x0008F448
			// (set) Token: 0x06001EDA RID: 7898 RVA: 0x00091270 File Offset: 0x0008F470
			public unsafe Vector2 topRightRadius
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_topRightRadius);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_topRightRadius)) = value;
				}
			}

			// Token: 0x17000960 RID: 2400
			// (get) Token: 0x06001EDB RID: 7899 RVA: 0x00091294 File Offset: 0x0008F494
			// (set) Token: 0x06001EDC RID: 7900 RVA: 0x000912BC File Offset: 0x0008F4BC
			public unsafe Vector2 bottomRightRadius
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_bottomRightRadius);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_bottomRightRadius)) = value;
				}
			}

			// Token: 0x17000961 RID: 2401
			// (get) Token: 0x06001EDD RID: 7901 RVA: 0x000912E0 File Offset: 0x0008F4E0
			// (set) Token: 0x06001EDE RID: 7902 RVA: 0x00091308 File Offset: 0x0008F508
			public unsafe Vector2 bottomLeftRadius
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_bottomLeftRadius);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_bottomLeftRadius)) = value;
				}
			}

			// Token: 0x17000962 RID: 2402
			// (get) Token: 0x06001EDF RID: 7903 RVA: 0x0009132C File Offset: 0x0008F52C
			// (set) Token: 0x06001EE0 RID: 7904 RVA: 0x00091354 File Offset: 0x0008F554
			public unsafe int leftSlice
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_leftSlice);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_leftSlice)) = value;
				}
			}

			// Token: 0x17000963 RID: 2403
			// (get) Token: 0x06001EE1 RID: 7905 RVA: 0x00091378 File Offset: 0x0008F578
			// (set) Token: 0x06001EE2 RID: 7906 RVA: 0x000913A0 File Offset: 0x0008F5A0
			public unsafe int topSlice
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_topSlice);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_topSlice)) = value;
				}
			}

			// Token: 0x17000964 RID: 2404
			// (get) Token: 0x06001EE3 RID: 7907 RVA: 0x000913C4 File Offset: 0x0008F5C4
			// (set) Token: 0x06001EE4 RID: 7908 RVA: 0x000913EC File Offset: 0x0008F5EC
			public unsafe int rightSlice
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_rightSlice);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_rightSlice)) = value;
				}
			}

			// Token: 0x17000965 RID: 2405
			// (get) Token: 0x06001EE5 RID: 7909 RVA: 0x00091410 File Offset: 0x0008F610
			// (set) Token: 0x06001EE6 RID: 7910 RVA: 0x00091438 File Offset: 0x0008F638
			public unsafe int bottomSlice
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_bottomSlice);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_bottomSlice)) = value;
				}
			}

			// Token: 0x17000966 RID: 2406
			// (get) Token: 0x06001EE7 RID: 7911 RVA: 0x0009145C File Offset: 0x0008F65C
			// (set) Token: 0x06001EE8 RID: 7912 RVA: 0x00091484 File Offset: 0x0008F684
			public unsafe float sliceScale
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_sliceScale);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_sliceScale)) = value;
				}
			}

			// Token: 0x17000967 RID: 2407
			// (get) Token: 0x06001EE9 RID: 7913 RVA: 0x000914A8 File Offset: 0x0008F6A8
			// (set) Token: 0x06001EEA RID: 7914 RVA: 0x000914D0 File Offset: 0x0008F6D0
			public unsafe Rect spriteGeomRect
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_spriteGeomRect);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_spriteGeomRect)) = value;
				}
			}

			// Token: 0x17000968 RID: 2408
			// (get) Token: 0x06001EEB RID: 7915 RVA: 0x000914F4 File Offset: 0x0008F6F4
			// (set) Token: 0x06001EEC RID: 7916 RVA: 0x0009151C File Offset: 0x0008F71C
			public unsafe Vector4 rectInset
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_rectInset);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_rectInset)) = value;
				}
			}

			// Token: 0x17000969 RID: 2409
			// (get) Token: 0x06001EED RID: 7917 RVA: 0x00091540 File Offset: 0x0008F740
			// (set) Token: 0x06001EEE RID: 7918 RVA: 0x00091568 File Offset: 0x0008F768
			public unsafe ColorPage colorPage
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_colorPage);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_colorPage)) = value;
				}
			}

			// Token: 0x1700096A RID: 2410
			// (get) Token: 0x06001EEF RID: 7919 RVA: 0x0009158C File Offset: 0x0008F78C
			// (set) Token: 0x06001EF0 RID: 7920 RVA: 0x000915B4 File Offset: 0x0008F7B4
			public unsafe MeshGenerationContext.MeshFlags meshFlags
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_meshFlags);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.RectangleParams.NativeFieldInfoPtr_meshFlags)) = value;
				}
			}

			// Token: 0x0400151B RID: 5403
			private static readonly IntPtr NativeFieldInfoPtr_rect;

			// Token: 0x0400151C RID: 5404
			private static readonly IntPtr NativeFieldInfoPtr_uv;

			// Token: 0x0400151D RID: 5405
			private static readonly IntPtr NativeFieldInfoPtr_color;

			// Token: 0x0400151E RID: 5406
			private static readonly IntPtr NativeFieldInfoPtr_texture;

			// Token: 0x0400151F RID: 5407
			private static readonly IntPtr NativeFieldInfoPtr_sprite;

			// Token: 0x04001520 RID: 5408
			private static readonly IntPtr NativeFieldInfoPtr_vectorImage;

			// Token: 0x04001521 RID: 5409
			private static readonly IntPtr NativeFieldInfoPtr_material;

			// Token: 0x04001522 RID: 5410
			private static readonly IntPtr NativeFieldInfoPtr_scaleMode;

			// Token: 0x04001523 RID: 5411
			private static readonly IntPtr NativeFieldInfoPtr_playmodeTintColor;

			// Token: 0x04001524 RID: 5412
			private static readonly IntPtr NativeFieldInfoPtr_topLeftRadius;

			// Token: 0x04001525 RID: 5413
			private static readonly IntPtr NativeFieldInfoPtr_topRightRadius;

			// Token: 0x04001526 RID: 5414
			private static readonly IntPtr NativeFieldInfoPtr_bottomRightRadius;

			// Token: 0x04001527 RID: 5415
			private static readonly IntPtr NativeFieldInfoPtr_bottomLeftRadius;

			// Token: 0x04001528 RID: 5416
			private static readonly IntPtr NativeFieldInfoPtr_leftSlice;

			// Token: 0x04001529 RID: 5417
			private static readonly IntPtr NativeFieldInfoPtr_topSlice;

			// Token: 0x0400152A RID: 5418
			private static readonly IntPtr NativeFieldInfoPtr_rightSlice;

			// Token: 0x0400152B RID: 5419
			private static readonly IntPtr NativeFieldInfoPtr_bottomSlice;

			// Token: 0x0400152C RID: 5420
			private static readonly IntPtr NativeFieldInfoPtr_sliceScale;

			// Token: 0x0400152D RID: 5421
			private static readonly IntPtr NativeFieldInfoPtr_spriteGeomRect;

			// Token: 0x0400152E RID: 5422
			private static readonly IntPtr NativeFieldInfoPtr_rectInset;

			// Token: 0x0400152F RID: 5423
			private static readonly IntPtr NativeFieldInfoPtr_colorPage;

			// Token: 0x04001530 RID: 5424
			private static readonly IntPtr NativeFieldInfoPtr_meshFlags;

			// Token: 0x04001531 RID: 5425
			private static readonly IntPtr NativeMethodInfoPtr_AdjustUVsForScaleMode_Private_Static_Void_Rect_Rect_Texture_ScaleMode_byref_Rect_byref_Rect_0;

			// Token: 0x04001532 RID: 5426
			private static readonly IntPtr NativeMethodInfoPtr_AdjustSpriteUVsForScaleMode_Private_Static_Void_Rect_Rect_Rect_Sprite_ScaleMode_byref_Rect_byref_Rect_0;

			// Token: 0x04001533 RID: 5427
			private static readonly IntPtr NativeMethodInfoPtr_RectIntersection_Private_Static_Rect_Rect_Rect_0;

			// Token: 0x04001534 RID: 5428
			private static readonly IntPtr NativeMethodInfoPtr_ComputeGeomRect_Private_Static_Rect_Sprite_0;

			// Token: 0x04001535 RID: 5429
			private static readonly IntPtr NativeMethodInfoPtr_ComputeUVRect_Private_Static_Rect_Sprite_0;

			// Token: 0x04001536 RID: 5430
			private static readonly IntPtr NativeMethodInfoPtr_ApplyPackingRotation_Private_Static_Rect_Rect_SpritePackingRotation_0;

			// Token: 0x04001537 RID: 5431
			private static readonly IntPtr NativeMethodInfoPtr_MakeTextured_Public_Static_RectangleParams_Rect_Rect_Texture_ScaleMode_ContextType_0;

			// Token: 0x04001538 RID: 5432
			private static readonly IntPtr NativeMethodInfoPtr_MakeSprite_Public_Static_RectangleParams_Rect_Rect_Sprite_ScaleMode_ContextType_Boolean_byref_Vector4_0;

			// Token: 0x04001539 RID: 5433
			private static readonly IntPtr NativeMethodInfoPtr_MakeVectorTextured_Public_Static_RectangleParams_Rect_Rect_VectorImage_ScaleMode_ContextType_0;

			// Token: 0x0400153A RID: 5434
			private static readonly IntPtr NativeMethodInfoPtr_HasRadius_Internal_Boolean_Single_0;
		}

		// Token: 0x02000258 RID: 600
		public sealed class TextParams : ValueType
		{
			// Token: 0x06001EF1 RID: 7921 RVA: 0x000915D8 File Offset: 0x0008F7D8
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 654188, RefRangeEnd = 654192, XrefRangeStart = 654167, XrefRangeEnd = 654188, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override int GetHashCode()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGenerationContextUtils.TextParams.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06001EF2 RID: 7922 RVA: 0x00091630 File Offset: 0x0008F830
			[CallerCount(6)]
			[CachedScanResults(RefRangeStart = 654234, RefRangeEnd = 654240, XrefRangeStart = 654192, XrefRangeEnd = 654234, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static MeshGenerationContextUtils.TextParams MakeStyleBased(VisualElement ve, string text)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(text);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGenerationContextUtils.TextParams.NativeMethodInfoPtr_MakeStyleBased_Internal_Static_TextParams_VisualElement_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new MeshGenerationContextUtils.TextParams(intPtr);
			}

			// Token: 0x06001EF3 RID: 7923 RVA: 0x0009169C File Offset: 0x0008F89C
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 654243, RefRangeEnd = 654248, XrefRangeStart = 654240, XrefRangeEnd = 654243, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static TextNativeSettings GetTextNativeSettings(MeshGenerationContextUtils.TextParams textParams, float scaling)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(textParams));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref scaling;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MeshGenerationContextUtils.TextParams.NativeMethodInfoPtr_GetTextNativeSettings_Internal_Static_TextNativeSettings_TextParams_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new TextNativeSettings(intPtr);
			}

			// Token: 0x06001EF4 RID: 7924 RVA: 0x00091708 File Offset: 0x0008F908
			// Note: this type is marked as 'beforefieldinit'.
			static TextParams()
			{
				Il2CppClassPointerStore<MeshGenerationContextUtils.TextParams>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<MeshGenerationContextUtils>.NativeClassPtr, "TextParams");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MeshGenerationContextUtils.TextParams>.NativeClassPtr);
				MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_rect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.TextParams>.NativeClassPtr, "rect");
				MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.TextParams>.NativeClassPtr, "text");
				MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_font = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.TextParams>.NativeClassPtr, "font");
				MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_fontDefinition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.TextParams>.NativeClassPtr, "fontDefinition");
				MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_fontSize = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.TextParams>.NativeClassPtr, "fontSize");
				MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_letterSpacing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.TextParams>.NativeClassPtr, "letterSpacing");
				MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_wordSpacing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.TextParams>.NativeClassPtr, "wordSpacing");
				MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_paragraphSpacing = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.TextParams>.NativeClassPtr, "paragraphSpacing");
				MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_fontStyle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.TextParams>.NativeClassPtr, "fontStyle");
				MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_fontColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.TextParams>.NativeClassPtr, "fontColor");
				MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_anchor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.TextParams>.NativeClassPtr, "anchor");
				MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_wordWrap = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.TextParams>.NativeClassPtr, "wordWrap");
				MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_wordWrapWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.TextParams>.NativeClassPtr, "wordWrapWidth");
				MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_richText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.TextParams>.NativeClassPtr, "richText");
				MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_playmodeTintColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.TextParams>.NativeClassPtr, "playmodeTintColor");
				MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_textOverflow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.TextParams>.NativeClassPtr, "textOverflow");
				MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_textOverflowPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.TextParams>.NativeClassPtr, "textOverflowPosition");
				MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_overflow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.TextParams>.NativeClassPtr, "overflow");
				MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_panel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MeshGenerationContextUtils.TextParams>.NativeClassPtr, "panel");
				MeshGenerationContextUtils.TextParams.NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGenerationContextUtils.TextParams>.NativeClassPtr, 100666863);
				MeshGenerationContextUtils.TextParams.NativeMethodInfoPtr_MakeStyleBased_Internal_Static_TextParams_VisualElement_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGenerationContextUtils.TextParams>.NativeClassPtr, 100666864);
				MeshGenerationContextUtils.TextParams.NativeMethodInfoPtr_GetTextNativeSettings_Internal_Static_TextNativeSettings_TextParams_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MeshGenerationContextUtils.TextParams>.NativeClassPtr, 100666865);
			}

			// Token: 0x06001EF5 RID: 7925 RVA: 0x0000679C File Offset: 0x0000499C
			public TextParams(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06001EF6 RID: 7926 RVA: 0x000918EB File Offset: 0x0008FAEB
			public TextParams()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MeshGenerationContextUtils.TextParams>.NativeClassPtr))
			{
			}

			// Token: 0x1700096B RID: 2411
			// (get) Token: 0x06001EF7 RID: 7927 RVA: 0x00091900 File Offset: 0x0008FB00
			// (set) Token: 0x06001EF8 RID: 7928 RVA: 0x00091928 File Offset: 0x0008FB28
			public unsafe Rect rect
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_rect);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_rect)) = value;
				}
			}

			// Token: 0x1700096C RID: 2412
			// (get) Token: 0x06001EF9 RID: 7929 RVA: 0x0009194C File Offset: 0x0008FB4C
			// (set) Token: 0x06001EFA RID: 7930 RVA: 0x00091975 File Offset: 0x0008FB75
			public unsafe string text
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_text);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_text), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700096D RID: 2413
			// (get) Token: 0x06001EFB RID: 7931 RVA: 0x0009199C File Offset: 0x0008FB9C
			// (set) Token: 0x06001EFC RID: 7932 RVA: 0x000919D0 File Offset: 0x0008FBD0
			public unsafe Font font
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_font);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Font>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_font), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700096E RID: 2414
			// (get) Token: 0x06001EFD RID: 7933 RVA: 0x000919F8 File Offset: 0x0008FBF8
			// (set) Token: 0x06001EFE RID: 7934 RVA: 0x00091A2A File Offset: 0x0008FC2A
			public FontDefinition fontDefinition
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_fontDefinition);
					return new FontDefinition(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<FontDefinition>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_fontDefinition), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<FontDefinition>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x1700096F RID: 2415
			// (get) Token: 0x06001EFF RID: 7935 RVA: 0x00091A60 File Offset: 0x0008FC60
			// (set) Token: 0x06001F00 RID: 7936 RVA: 0x00091A88 File Offset: 0x0008FC88
			public unsafe int fontSize
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_fontSize);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_fontSize)) = value;
				}
			}

			// Token: 0x17000970 RID: 2416
			// (get) Token: 0x06001F01 RID: 7937 RVA: 0x00091AAC File Offset: 0x0008FCAC
			// (set) Token: 0x06001F02 RID: 7938 RVA: 0x00091AD4 File Offset: 0x0008FCD4
			public unsafe Length letterSpacing
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_letterSpacing);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_letterSpacing)) = value;
				}
			}

			// Token: 0x17000971 RID: 2417
			// (get) Token: 0x06001F03 RID: 7939 RVA: 0x00091AF8 File Offset: 0x0008FCF8
			// (set) Token: 0x06001F04 RID: 7940 RVA: 0x00091B20 File Offset: 0x0008FD20
			public unsafe Length wordSpacing
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_wordSpacing);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_wordSpacing)) = value;
				}
			}

			// Token: 0x17000972 RID: 2418
			// (get) Token: 0x06001F05 RID: 7941 RVA: 0x00091B44 File Offset: 0x0008FD44
			// (set) Token: 0x06001F06 RID: 7942 RVA: 0x00091B6C File Offset: 0x0008FD6C
			public unsafe Length paragraphSpacing
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_paragraphSpacing);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_paragraphSpacing)) = value;
				}
			}

			// Token: 0x17000973 RID: 2419
			// (get) Token: 0x06001F07 RID: 7943 RVA: 0x00091B90 File Offset: 0x0008FD90
			// (set) Token: 0x06001F08 RID: 7944 RVA: 0x00091BB8 File Offset: 0x0008FDB8
			public unsafe FontStyle fontStyle
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_fontStyle);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_fontStyle)) = value;
				}
			}

			// Token: 0x17000974 RID: 2420
			// (get) Token: 0x06001F09 RID: 7945 RVA: 0x00091BDC File Offset: 0x0008FDDC
			// (set) Token: 0x06001F0A RID: 7946 RVA: 0x00091C04 File Offset: 0x0008FE04
			public unsafe Color fontColor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_fontColor);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_fontColor)) = value;
				}
			}

			// Token: 0x17000975 RID: 2421
			// (get) Token: 0x06001F0B RID: 7947 RVA: 0x00091C28 File Offset: 0x0008FE28
			// (set) Token: 0x06001F0C RID: 7948 RVA: 0x00091C50 File Offset: 0x0008FE50
			public unsafe TextAnchor anchor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_anchor);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_anchor)) = value;
				}
			}

			// Token: 0x17000976 RID: 2422
			// (get) Token: 0x06001F0D RID: 7949 RVA: 0x00091C74 File Offset: 0x0008FE74
			// (set) Token: 0x06001F0E RID: 7950 RVA: 0x00091C9C File Offset: 0x0008FE9C
			public unsafe bool wordWrap
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_wordWrap);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_wordWrap)) = value;
				}
			}

			// Token: 0x17000977 RID: 2423
			// (get) Token: 0x06001F0F RID: 7951 RVA: 0x00091CC0 File Offset: 0x0008FEC0
			// (set) Token: 0x06001F10 RID: 7952 RVA: 0x00091CE8 File Offset: 0x0008FEE8
			public unsafe float wordWrapWidth
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_wordWrapWidth);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_wordWrapWidth)) = value;
				}
			}

			// Token: 0x17000978 RID: 2424
			// (get) Token: 0x06001F11 RID: 7953 RVA: 0x00091D0C File Offset: 0x0008FF0C
			// (set) Token: 0x06001F12 RID: 7954 RVA: 0x00091D34 File Offset: 0x0008FF34
			public unsafe bool richText
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_richText);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_richText)) = value;
				}
			}

			// Token: 0x17000979 RID: 2425
			// (get) Token: 0x06001F13 RID: 7955 RVA: 0x00091D58 File Offset: 0x0008FF58
			// (set) Token: 0x06001F14 RID: 7956 RVA: 0x00091D80 File Offset: 0x0008FF80
			public unsafe Color playmodeTintColor
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_playmodeTintColor);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_playmodeTintColor)) = value;
				}
			}

			// Token: 0x1700097A RID: 2426
			// (get) Token: 0x06001F15 RID: 7957 RVA: 0x00091DA4 File Offset: 0x0008FFA4
			// (set) Token: 0x06001F16 RID: 7958 RVA: 0x00091DCC File Offset: 0x0008FFCC
			public unsafe TextOverflow textOverflow
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_textOverflow);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_textOverflow)) = value;
				}
			}

			// Token: 0x1700097B RID: 2427
			// (get) Token: 0x06001F17 RID: 7959 RVA: 0x00091DF0 File Offset: 0x0008FFF0
			// (set) Token: 0x06001F18 RID: 7960 RVA: 0x00091E18 File Offset: 0x00090018
			public unsafe TextOverflowPosition textOverflowPosition
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_textOverflowPosition);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_textOverflowPosition)) = value;
				}
			}

			// Token: 0x1700097C RID: 2428
			// (get) Token: 0x06001F19 RID: 7961 RVA: 0x00091E3C File Offset: 0x0009003C
			// (set) Token: 0x06001F1A RID: 7962 RVA: 0x00091E64 File Offset: 0x00090064
			public unsafe OverflowInternal overflow
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_overflow);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_overflow)) = value;
				}
			}

			// Token: 0x1700097D RID: 2429
			// (get) Token: 0x06001F1B RID: 7963 RVA: 0x00091E88 File Offset: 0x00090088
			// (set) Token: 0x06001F1C RID: 7964 RVA: 0x00091EBC File Offset: 0x000900BC
			public unsafe IPanel panel
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_panel);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IPanel>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(MeshGenerationContextUtils.TextParams.NativeFieldInfoPtr_panel), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400153B RID: 5435
			private static readonly IntPtr NativeFieldInfoPtr_rect;

			// Token: 0x0400153C RID: 5436
			private static readonly IntPtr NativeFieldInfoPtr_text;

			// Token: 0x0400153D RID: 5437
			private static readonly IntPtr NativeFieldInfoPtr_font;

			// Token: 0x0400153E RID: 5438
			private static readonly IntPtr NativeFieldInfoPtr_fontDefinition;

			// Token: 0x0400153F RID: 5439
			private static readonly IntPtr NativeFieldInfoPtr_fontSize;

			// Token: 0x04001540 RID: 5440
			private static readonly IntPtr NativeFieldInfoPtr_letterSpacing;

			// Token: 0x04001541 RID: 5441
			private static readonly IntPtr NativeFieldInfoPtr_wordSpacing;

			// Token: 0x04001542 RID: 5442
			private static readonly IntPtr NativeFieldInfoPtr_paragraphSpacing;

			// Token: 0x04001543 RID: 5443
			private static readonly IntPtr NativeFieldInfoPtr_fontStyle;

			// Token: 0x04001544 RID: 5444
			private static readonly IntPtr NativeFieldInfoPtr_fontColor;

			// Token: 0x04001545 RID: 5445
			private static readonly IntPtr NativeFieldInfoPtr_anchor;

			// Token: 0x04001546 RID: 5446
			private static readonly IntPtr NativeFieldInfoPtr_wordWrap;

			// Token: 0x04001547 RID: 5447
			private static readonly IntPtr NativeFieldInfoPtr_wordWrapWidth;

			// Token: 0x04001548 RID: 5448
			private static readonly IntPtr NativeFieldInfoPtr_richText;

			// Token: 0x04001549 RID: 5449
			private static readonly IntPtr NativeFieldInfoPtr_playmodeTintColor;

			// Token: 0x0400154A RID: 5450
			private static readonly IntPtr NativeFieldInfoPtr_textOverflow;

			// Token: 0x0400154B RID: 5451
			private static readonly IntPtr NativeFieldInfoPtr_textOverflowPosition;

			// Token: 0x0400154C RID: 5452
			private static readonly IntPtr NativeFieldInfoPtr_overflow;

			// Token: 0x0400154D RID: 5453
			private static readonly IntPtr NativeFieldInfoPtr_panel;

			// Token: 0x0400154E RID: 5454
			private static readonly IntPtr NativeMethodInfoPtr_GetHashCode_Public_Virtual_Int32_0;

			// Token: 0x0400154F RID: 5455
			private static readonly IntPtr NativeMethodInfoPtr_MakeStyleBased_Internal_Static_TextParams_VisualElement_String_0;

			// Token: 0x04001550 RID: 5456
			private static readonly IntPtr NativeMethodInfoPtr_GetTextNativeSettings_Internal_Static_TextNativeSettings_TextParams_Single_0;
		}
	}
}
