using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using UnityEngine.UIElements.StyleSheets;

namespace UnityEngine.UIElements.Experimental
{
	// Token: 0x02000379 RID: 889
	public sealed class StyleValues : ValueType
	{
		// Token: 0x17000F0D RID: 3853
		// (get) Token: 0x0600300F RID: 12303 RVA: 0x000E1DC8 File Offset: 0x000DFFC8
		// (set) Token: 0x06002FE9 RID: 12265 RVA: 0x000E0E88 File Offset: 0x000DF088
		public unsafe float top
		{
			get
			{
				return this.Values().GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.Top).value;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 676682, RefRangeEnd = 676683, XrefRangeStart = 676680, XrefRangeEnd = 676682, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_set_top_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F0E RID: 3854
		// (get) Token: 0x06003010 RID: 12304 RVA: 0x000E1DF4 File Offset: 0x000DFFF4
		// (set) Token: 0x06002FEA RID: 12266 RVA: 0x000E0EE4 File Offset: 0x000DF0E4
		public unsafe float left
		{
			get
			{
				return this.Values().GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.Left).value;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 676685, RefRangeEnd = 676686, XrefRangeStart = 676683, XrefRangeEnd = 676685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_set_left_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F0F RID: 3855
		// (get) Token: 0x06003011 RID: 12305 RVA: 0x000E1E20 File Offset: 0x000E0020
		// (set) Token: 0x06002FEB RID: 12267 RVA: 0x000E0F40 File Offset: 0x000DF140
		public unsafe float width
		{
			get
			{
				return this.Values().GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.Width).value;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 676688, RefRangeEnd = 676689, XrefRangeStart = 676686, XrefRangeEnd = 676688, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_set_width_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F10 RID: 3856
		// (get) Token: 0x06003012 RID: 12306 RVA: 0x000E1E4C File Offset: 0x000E004C
		// (set) Token: 0x06002FEC RID: 12268 RVA: 0x000E0F9C File Offset: 0x000DF19C
		public unsafe float height
		{
			get
			{
				return this.Values().GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.Height).value;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 676691, RefRangeEnd = 676693, XrefRangeStart = 676689, XrefRangeEnd = 676691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_set_height_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F11 RID: 3857
		// (get) Token: 0x06003013 RID: 12307 RVA: 0x000E1E78 File Offset: 0x000E0078
		// (set) Token: 0x06002FED RID: 12269 RVA: 0x000E0FF8 File Offset: 0x000DF1F8
		public unsafe float right
		{
			get
			{
				return this.Values().GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.Right).value;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 676695, RefRangeEnd = 676696, XrefRangeStart = 676693, XrefRangeEnd = 676695, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_set_right_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F12 RID: 3858
		// (get) Token: 0x06003014 RID: 12308 RVA: 0x000E1EA4 File Offset: 0x000E00A4
		// (set) Token: 0x06002FEE RID: 12270 RVA: 0x000E1054 File Offset: 0x000DF254
		public unsafe float bottom
		{
			get
			{
				return this.Values().GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.Bottom).value;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 676698, RefRangeEnd = 676699, XrefRangeStart = 676696, XrefRangeEnd = 676698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_set_bottom_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F13 RID: 3859
		// (get) Token: 0x06003015 RID: 12309 RVA: 0x000E1ED0 File Offset: 0x000E00D0
		// (set) Token: 0x06002FEF RID: 12271 RVA: 0x000E10B0 File Offset: 0x000DF2B0
		public unsafe Color color
		{
			get
			{
				return this.Values().GetStyleColor(UnityEngine.UIElements.StyleSheets.StylePropertyId.Color).value;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 676701, RefRangeEnd = 676702, XrefRangeStart = 676699, XrefRangeEnd = 676701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_set_color_Public_set_Void_Color_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F14 RID: 3860
		// (get) Token: 0x06003016 RID: 12310 RVA: 0x000E1EFC File Offset: 0x000E00FC
		// (set) Token: 0x06002FF0 RID: 12272 RVA: 0x000E110C File Offset: 0x000DF30C
		public unsafe Color backgroundColor
		{
			get
			{
				return this.Values().GetStyleColor(UnityEngine.UIElements.StyleSheets.StylePropertyId.BackgroundColor).value;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 676704, RefRangeEnd = 676705, XrefRangeStart = 676702, XrefRangeEnd = 676704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_set_backgroundColor_Public_set_Void_Color_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F15 RID: 3861
		// (get) Token: 0x06003017 RID: 12311 RVA: 0x000E1F28 File Offset: 0x000E0128
		// (set) Token: 0x06002FF1 RID: 12273 RVA: 0x000E1168 File Offset: 0x000DF368
		public unsafe Color unityBackgroundImageTintColor
		{
			get
			{
				return this.Values().GetStyleColor(UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityBackgroundImageTintColor).value;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 676707, RefRangeEnd = 676708, XrefRangeStart = 676705, XrefRangeEnd = 676707, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_set_unityBackgroundImageTintColor_Public_set_Void_Color_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F16 RID: 3862
		// (get) Token: 0x06003018 RID: 12312 RVA: 0x000E1F54 File Offset: 0x000E0154
		// (set) Token: 0x06002FF2 RID: 12274 RVA: 0x000E11C4 File Offset: 0x000DF3C4
		public unsafe Color borderColor
		{
			get
			{
				return this.Values().GetStyleColor(UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderColor).value;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 676710, RefRangeEnd = 676711, XrefRangeStart = 676708, XrefRangeEnd = 676710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_set_borderColor_Public_set_Void_Color_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F17 RID: 3863
		// (get) Token: 0x06003019 RID: 12313 RVA: 0x000E1F80 File Offset: 0x000E0180
		// (set) Token: 0x06002FF3 RID: 12275 RVA: 0x000E1220 File Offset: 0x000DF420
		public unsafe float marginLeft
		{
			get
			{
				return this.Values().GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.MarginLeft).value;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 676713, RefRangeEnd = 676714, XrefRangeStart = 676711, XrefRangeEnd = 676713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_set_marginLeft_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F18 RID: 3864
		// (get) Token: 0x0600301A RID: 12314 RVA: 0x000E1FAC File Offset: 0x000E01AC
		// (set) Token: 0x06002FF4 RID: 12276 RVA: 0x000E127C File Offset: 0x000DF47C
		public unsafe float marginTop
		{
			get
			{
				return this.Values().GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.MarginTop).value;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 676716, RefRangeEnd = 676717, XrefRangeStart = 676714, XrefRangeEnd = 676716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_set_marginTop_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F19 RID: 3865
		// (get) Token: 0x0600301B RID: 12315 RVA: 0x000E1FD8 File Offset: 0x000E01D8
		// (set) Token: 0x06002FF5 RID: 12277 RVA: 0x000E12D8 File Offset: 0x000DF4D8
		public unsafe float marginRight
		{
			get
			{
				return this.Values().GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.MarginRight).value;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 676719, RefRangeEnd = 676720, XrefRangeStart = 676717, XrefRangeEnd = 676719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_set_marginRight_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F1A RID: 3866
		// (get) Token: 0x0600301C RID: 12316 RVA: 0x000E2004 File Offset: 0x000E0204
		// (set) Token: 0x06002FF6 RID: 12278 RVA: 0x000E1334 File Offset: 0x000DF534
		public unsafe float marginBottom
		{
			get
			{
				return this.Values().GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.MarginBottom).value;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 676722, RefRangeEnd = 676723, XrefRangeStart = 676720, XrefRangeEnd = 676722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_set_marginBottom_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F1B RID: 3867
		// (get) Token: 0x0600301D RID: 12317 RVA: 0x000E2030 File Offset: 0x000E0230
		// (set) Token: 0x06002FF7 RID: 12279 RVA: 0x000E1390 File Offset: 0x000DF590
		public unsafe float paddingLeft
		{
			get
			{
				return this.Values().GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.PaddingLeft).value;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 676725, RefRangeEnd = 676726, XrefRangeStart = 676723, XrefRangeEnd = 676725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_set_paddingLeft_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F1C RID: 3868
		// (get) Token: 0x06002FF8 RID: 12280 RVA: 0x000E13EC File Offset: 0x000DF5EC
		// (set) Token: 0x06002FF9 RID: 12281 RVA: 0x000E1444 File Offset: 0x000DF644
		public unsafe float paddingTop
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 676729, RefRangeEnd = 676730, XrefRangeStart = 676726, XrefRangeEnd = 676729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_get_paddingTop_Public_get_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 676732, RefRangeEnd = 676735, XrefRangeStart = 676730, XrefRangeEnd = 676732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_set_paddingTop_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F1D RID: 3869
		// (get) Token: 0x0600301E RID: 12318 RVA: 0x000E205C File Offset: 0x000E025C
		// (set) Token: 0x06002FFA RID: 12282 RVA: 0x000E14A0 File Offset: 0x000DF6A0
		public unsafe float paddingRight
		{
			get
			{
				return this.Values().GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.PaddingRight).value;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 676737, RefRangeEnd = 676738, XrefRangeStart = 676735, XrefRangeEnd = 676737, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_set_paddingRight_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F1E RID: 3870
		// (get) Token: 0x0600301F RID: 12319 RVA: 0x000E2088 File Offset: 0x000E0288
		// (set) Token: 0x06002FFB RID: 12283 RVA: 0x000E14FC File Offset: 0x000DF6FC
		public unsafe float paddingBottom
		{
			get
			{
				return this.Values().GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.PaddingBottom).value;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 676740, RefRangeEnd = 676741, XrefRangeStart = 676738, XrefRangeEnd = 676740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_set_paddingBottom_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F1F RID: 3871
		// (get) Token: 0x06003020 RID: 12320 RVA: 0x000E20B4 File Offset: 0x000E02B4
		// (set) Token: 0x06002FFC RID: 12284 RVA: 0x000E1558 File Offset: 0x000DF758
		public unsafe float borderLeftWidth
		{
			get
			{
				return this.Values().GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderLeftWidth).value;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 676743, RefRangeEnd = 676744, XrefRangeStart = 676741, XrefRangeEnd = 676743, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_set_borderLeftWidth_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F20 RID: 3872
		// (get) Token: 0x06003021 RID: 12321 RVA: 0x000E20E0 File Offset: 0x000E02E0
		// (set) Token: 0x06002FFD RID: 12285 RVA: 0x000E15B4 File Offset: 0x000DF7B4
		public unsafe float borderRightWidth
		{
			get
			{
				return this.Values().GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderRightWidth).value;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 676746, RefRangeEnd = 676747, XrefRangeStart = 676744, XrefRangeEnd = 676746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_set_borderRightWidth_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F21 RID: 3873
		// (get) Token: 0x06003022 RID: 12322 RVA: 0x000E210C File Offset: 0x000E030C
		// (set) Token: 0x06002FFE RID: 12286 RVA: 0x000E1610 File Offset: 0x000DF810
		public unsafe float borderTopWidth
		{
			get
			{
				return this.Values().GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderTopWidth).value;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 676749, RefRangeEnd = 676750, XrefRangeStart = 676747, XrefRangeEnd = 676749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_set_borderTopWidth_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F22 RID: 3874
		// (get) Token: 0x06003023 RID: 12323 RVA: 0x000E2138 File Offset: 0x000E0338
		// (set) Token: 0x06002FFF RID: 12287 RVA: 0x000E166C File Offset: 0x000DF86C
		public unsafe float borderBottomWidth
		{
			get
			{
				return this.Values().GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderBottomWidth).value;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 676752, RefRangeEnd = 676753, XrefRangeStart = 676750, XrefRangeEnd = 676752, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_set_borderBottomWidth_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F23 RID: 3875
		// (get) Token: 0x06003024 RID: 12324 RVA: 0x000E2164 File Offset: 0x000E0364
		// (set) Token: 0x06003000 RID: 12288 RVA: 0x000E16C8 File Offset: 0x000DF8C8
		public unsafe float borderTopLeftRadius
		{
			get
			{
				return this.Values().GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderTopLeftRadius).value;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 676755, RefRangeEnd = 676756, XrefRangeStart = 676753, XrefRangeEnd = 676755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_set_borderTopLeftRadius_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F24 RID: 3876
		// (get) Token: 0x06003025 RID: 12325 RVA: 0x000E2190 File Offset: 0x000E0390
		// (set) Token: 0x06003001 RID: 12289 RVA: 0x000E1724 File Offset: 0x000DF924
		public unsafe float borderTopRightRadius
		{
			get
			{
				return this.Values().GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderTopRightRadius).value;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 676758, RefRangeEnd = 676759, XrefRangeStart = 676756, XrefRangeEnd = 676758, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_set_borderTopRightRadius_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F25 RID: 3877
		// (get) Token: 0x06003026 RID: 12326 RVA: 0x000E21BC File Offset: 0x000E03BC
		// (set) Token: 0x06003002 RID: 12290 RVA: 0x000E1780 File Offset: 0x000DF980
		public unsafe float borderBottomLeftRadius
		{
			get
			{
				return this.Values().GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderBottomLeftRadius).value;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 676761, RefRangeEnd = 676762, XrefRangeStart = 676759, XrefRangeEnd = 676761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_set_borderBottomLeftRadius_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F26 RID: 3878
		// (get) Token: 0x06003027 RID: 12327 RVA: 0x000E21E8 File Offset: 0x000E03E8
		// (set) Token: 0x06003003 RID: 12291 RVA: 0x000E17DC File Offset: 0x000DF9DC
		public unsafe float borderBottomRightRadius
		{
			get
			{
				return this.Values().GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderBottomRightRadius).value;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 676764, RefRangeEnd = 676765, XrefRangeStart = 676762, XrefRangeEnd = 676764, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_set_borderBottomRightRadius_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F27 RID: 3879
		// (get) Token: 0x06003028 RID: 12328 RVA: 0x000E2214 File Offset: 0x000E0414
		// (set) Token: 0x06003004 RID: 12292 RVA: 0x000E1838 File Offset: 0x000DFA38
		public unsafe float opacity
		{
			get
			{
				return this.Values().GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.Opacity).value;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 676767, RefRangeEnd = 676768, XrefRangeStart = 676765, XrefRangeEnd = 676767, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_set_opacity_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F28 RID: 3880
		// (get) Token: 0x06003029 RID: 12329 RVA: 0x000E2240 File Offset: 0x000E0440
		// (set) Token: 0x06003005 RID: 12293 RVA: 0x000E1894 File Offset: 0x000DFA94
		public unsafe float flexGrow
		{
			get
			{
				return this.Values().GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.FlexGrow).value;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 676770, RefRangeEnd = 676772, XrefRangeStart = 676768, XrefRangeEnd = 676770, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_set_flexGrow_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000F29 RID: 3881
		// (get) Token: 0x0600302A RID: 12330 RVA: 0x000E226C File Offset: 0x000E046C
		// (set) Token: 0x06003006 RID: 12294 RVA: 0x000E18F0 File Offset: 0x000DFAF0
		public unsafe float flexShrink
		{
			get
			{
				return this.Values().GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.FlexShrink).value;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 676770, RefRangeEnd = 676772, XrefRangeStart = 676770, XrefRangeEnd = 676772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_set_flexShrink_Public_set_Void_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06003007 RID: 12295 RVA: 0x000E194C File Offset: 0x000DFB4C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676774, RefRangeEnd = 676775, XrefRangeStart = 676772, XrefRangeEnd = 676774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetValue(UnityEngine.UIElements.StyleSheets.StylePropertyId id, float value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_SetValue_Internal_Void_StylePropertyId_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003008 RID: 12296 RVA: 0x000E19B8 File Offset: 0x000DFBB8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 676777, RefRangeEnd = 676778, XrefRangeStart = 676775, XrefRangeEnd = 676777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetValue(UnityEngine.UIElements.StyleSheets.StylePropertyId id, Color value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_SetValue_Internal_Void_StylePropertyId_Color_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06003009 RID: 12297 RVA: 0x000E1A24 File Offset: 0x000DFC24
		[CallerCount(32)]
		[CachedScanResults(RefRangeStart = 676783, RefRangeEnd = 676815, XrefRangeStart = 676778, XrefRangeEnd = 676783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe StyleValueCollection Values()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(StyleValues.NativeMethodInfoPtr_Values_Internal_StyleValueCollection_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<StyleValueCollection>(intPtr3) : null;
		}

		// Token: 0x0600300A RID: 12298 RVA: 0x000E1A80 File Offset: 0x000DFC80
		// Note: this type is marked as 'beforefieldinit'.
		static StyleValues()
		{
			Il2CppClassPointerStore<StyleValues>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements.Experimental", "StyleValues");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<StyleValues>.NativeClassPtr);
			StyleValues.NativeFieldInfoPtr_m_StyleValues = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, "m_StyleValues");
			StyleValues.NativeMethodInfoPtr_set_top_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668718);
			StyleValues.NativeMethodInfoPtr_set_left_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668719);
			StyleValues.NativeMethodInfoPtr_set_width_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668720);
			StyleValues.NativeMethodInfoPtr_set_height_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668721);
			StyleValues.NativeMethodInfoPtr_set_right_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668722);
			StyleValues.NativeMethodInfoPtr_set_bottom_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668723);
			StyleValues.NativeMethodInfoPtr_set_color_Public_set_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668724);
			StyleValues.NativeMethodInfoPtr_set_backgroundColor_Public_set_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668725);
			StyleValues.NativeMethodInfoPtr_set_unityBackgroundImageTintColor_Public_set_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668726);
			StyleValues.NativeMethodInfoPtr_set_borderColor_Public_set_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668727);
			StyleValues.NativeMethodInfoPtr_set_marginLeft_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668728);
			StyleValues.NativeMethodInfoPtr_set_marginTop_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668729);
			StyleValues.NativeMethodInfoPtr_set_marginRight_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668730);
			StyleValues.NativeMethodInfoPtr_set_marginBottom_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668731);
			StyleValues.NativeMethodInfoPtr_set_paddingLeft_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668732);
			StyleValues.NativeMethodInfoPtr_get_paddingTop_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668733);
			StyleValues.NativeMethodInfoPtr_set_paddingTop_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668734);
			StyleValues.NativeMethodInfoPtr_set_paddingRight_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668735);
			StyleValues.NativeMethodInfoPtr_set_paddingBottom_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668736);
			StyleValues.NativeMethodInfoPtr_set_borderLeftWidth_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668737);
			StyleValues.NativeMethodInfoPtr_set_borderRightWidth_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668738);
			StyleValues.NativeMethodInfoPtr_set_borderTopWidth_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668739);
			StyleValues.NativeMethodInfoPtr_set_borderBottomWidth_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668740);
			StyleValues.NativeMethodInfoPtr_set_borderTopLeftRadius_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668741);
			StyleValues.NativeMethodInfoPtr_set_borderTopRightRadius_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668742);
			StyleValues.NativeMethodInfoPtr_set_borderBottomLeftRadius_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668743);
			StyleValues.NativeMethodInfoPtr_set_borderBottomRightRadius_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668744);
			StyleValues.NativeMethodInfoPtr_set_opacity_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668745);
			StyleValues.NativeMethodInfoPtr_set_flexGrow_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668746);
			StyleValues.NativeMethodInfoPtr_set_flexShrink_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668747);
			StyleValues.NativeMethodInfoPtr_SetValue_Internal_Void_StylePropertyId_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668748);
			StyleValues.NativeMethodInfoPtr_SetValue_Internal_Void_StylePropertyId_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668749);
			StyleValues.NativeMethodInfoPtr_Values_Internal_StyleValueCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<StyleValues>.NativeClassPtr, 100668750);
		}

		// Token: 0x0600300B RID: 12299 RVA: 0x0000679C File Offset: 0x0000499C
		public StyleValues(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0600300C RID: 12300 RVA: 0x000E1D58 File Offset: 0x000DFF58
		public StyleValues()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<StyleValues>.NativeClassPtr))
		{
		}

		// Token: 0x17000F0C RID: 3852
		// (get) Token: 0x0600300D RID: 12301 RVA: 0x000E1D6C File Offset: 0x000DFF6C
		// (set) Token: 0x0600300E RID: 12302 RVA: 0x000E1DA0 File Offset: 0x000DFFA0
		public unsafe StyleValueCollection m_StyleValues
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleValues.NativeFieldInfoPtr_m_StyleValues);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleValueCollection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(StyleValues.NativeFieldInfoPtr_m_StyleValues), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400223E RID: 8766
		private static readonly IntPtr NativeFieldInfoPtr_m_StyleValues;

		// Token: 0x0400223F RID: 8767
		private static readonly IntPtr NativeMethodInfoPtr_set_top_Public_set_Void_Single_0;

		// Token: 0x04002240 RID: 8768
		private static readonly IntPtr NativeMethodInfoPtr_set_left_Public_set_Void_Single_0;

		// Token: 0x04002241 RID: 8769
		private static readonly IntPtr NativeMethodInfoPtr_set_width_Public_set_Void_Single_0;

		// Token: 0x04002242 RID: 8770
		private static readonly IntPtr NativeMethodInfoPtr_set_height_Public_set_Void_Single_0;

		// Token: 0x04002243 RID: 8771
		private static readonly IntPtr NativeMethodInfoPtr_set_right_Public_set_Void_Single_0;

		// Token: 0x04002244 RID: 8772
		private static readonly IntPtr NativeMethodInfoPtr_set_bottom_Public_set_Void_Single_0;

		// Token: 0x04002245 RID: 8773
		private static readonly IntPtr NativeMethodInfoPtr_set_color_Public_set_Void_Color_0;

		// Token: 0x04002246 RID: 8774
		private static readonly IntPtr NativeMethodInfoPtr_set_backgroundColor_Public_set_Void_Color_0;

		// Token: 0x04002247 RID: 8775
		private static readonly IntPtr NativeMethodInfoPtr_set_unityBackgroundImageTintColor_Public_set_Void_Color_0;

		// Token: 0x04002248 RID: 8776
		private static readonly IntPtr NativeMethodInfoPtr_set_borderColor_Public_set_Void_Color_0;

		// Token: 0x04002249 RID: 8777
		private static readonly IntPtr NativeMethodInfoPtr_set_marginLeft_Public_set_Void_Single_0;

		// Token: 0x0400224A RID: 8778
		private static readonly IntPtr NativeMethodInfoPtr_set_marginTop_Public_set_Void_Single_0;

		// Token: 0x0400224B RID: 8779
		private static readonly IntPtr NativeMethodInfoPtr_set_marginRight_Public_set_Void_Single_0;

		// Token: 0x0400224C RID: 8780
		private static readonly IntPtr NativeMethodInfoPtr_set_marginBottom_Public_set_Void_Single_0;

		// Token: 0x0400224D RID: 8781
		private static readonly IntPtr NativeMethodInfoPtr_set_paddingLeft_Public_set_Void_Single_0;

		// Token: 0x0400224E RID: 8782
		private static readonly IntPtr NativeMethodInfoPtr_get_paddingTop_Public_get_Single_0;

		// Token: 0x0400224F RID: 8783
		private static readonly IntPtr NativeMethodInfoPtr_set_paddingTop_Public_set_Void_Single_0;

		// Token: 0x04002250 RID: 8784
		private static readonly IntPtr NativeMethodInfoPtr_set_paddingRight_Public_set_Void_Single_0;

		// Token: 0x04002251 RID: 8785
		private static readonly IntPtr NativeMethodInfoPtr_set_paddingBottom_Public_set_Void_Single_0;

		// Token: 0x04002252 RID: 8786
		private static readonly IntPtr NativeMethodInfoPtr_set_borderLeftWidth_Public_set_Void_Single_0;

		// Token: 0x04002253 RID: 8787
		private static readonly IntPtr NativeMethodInfoPtr_set_borderRightWidth_Public_set_Void_Single_0;

		// Token: 0x04002254 RID: 8788
		private static readonly IntPtr NativeMethodInfoPtr_set_borderTopWidth_Public_set_Void_Single_0;

		// Token: 0x04002255 RID: 8789
		private static readonly IntPtr NativeMethodInfoPtr_set_borderBottomWidth_Public_set_Void_Single_0;

		// Token: 0x04002256 RID: 8790
		private static readonly IntPtr NativeMethodInfoPtr_set_borderTopLeftRadius_Public_set_Void_Single_0;

		// Token: 0x04002257 RID: 8791
		private static readonly IntPtr NativeMethodInfoPtr_set_borderTopRightRadius_Public_set_Void_Single_0;

		// Token: 0x04002258 RID: 8792
		private static readonly IntPtr NativeMethodInfoPtr_set_borderBottomLeftRadius_Public_set_Void_Single_0;

		// Token: 0x04002259 RID: 8793
		private static readonly IntPtr NativeMethodInfoPtr_set_borderBottomRightRadius_Public_set_Void_Single_0;

		// Token: 0x0400225A RID: 8794
		private static readonly IntPtr NativeMethodInfoPtr_set_opacity_Public_set_Void_Single_0;

		// Token: 0x0400225B RID: 8795
		private static readonly IntPtr NativeMethodInfoPtr_set_flexGrow_Public_set_Void_Single_0;

		// Token: 0x0400225C RID: 8796
		private static readonly IntPtr NativeMethodInfoPtr_set_flexShrink_Public_set_Void_Single_0;

		// Token: 0x0400225D RID: 8797
		private static readonly IntPtr NativeMethodInfoPtr_SetValue_Internal_Void_StylePropertyId_Single_0;

		// Token: 0x0400225E RID: 8798
		private static readonly IntPtr NativeMethodInfoPtr_SetValue_Internal_Void_StylePropertyId_Color_0;

		// Token: 0x0400225F RID: 8799
		private static readonly IntPtr NativeMethodInfoPtr_Values_Internal_StyleValueCollection_0;
	}
}
