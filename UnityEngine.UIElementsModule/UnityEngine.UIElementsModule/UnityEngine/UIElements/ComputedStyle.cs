using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.UIElements.StyleSheets;
using UnityEngine.Yoga;

namespace UnityEngine.UIElements
{
	// Token: 0x02000265 RID: 613
	public sealed class ComputedStyle : ValueType
	{
		// Token: 0x170009AD RID: 2477
		// (get) Token: 0x06001FB9 RID: 8121 RVA: 0x00094A6C File Offset: 0x00092C6C
		public unsafe int customPropertiesCount
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 655123, RefRangeEnd = 655125, XrefRangeStart = 655120, XrefRangeEnd = 655123, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_customPropertiesCount_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x06001FBA RID: 8122 RVA: 0x00094AC4 File Offset: 0x00092CC4
		public unsafe bool hasTransition
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 655125, RefRangeEnd = 655129, XrefRangeStart = 655125, XrefRangeEnd = 655125, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_hasTransition_Public_get_Boolean_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001FBB RID: 8123 RVA: 0x00094B1C File Offset: 0x00092D1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 655149, RefRangeEnd = 655150, XrefRangeStart = 655129, XrefRangeEnd = 655149, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void FinalizeApply(ref ComputedStyle parentStyle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(parentStyle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_FinalizeApply_Public_Void_byref_ComputedStyle_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001FBC RID: 8124 RVA: 0x00094B7C File Offset: 0x00092D7C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 655307, RefRangeEnd = 655310, XrefRangeStart = 655150, XrefRangeEnd = 655307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SyncWithLayout(YogaNode targetNode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(targetNode);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_SyncWithLayout_Public_Void_YogaNode_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001FBD RID: 8125 RVA: 0x00094BDC File Offset: 0x00092DDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 655310, XrefRangeEnd = 655313, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ApplyGlobalKeyword(UnityEngine.UIElements.StyleSheets.StylePropertyReader reader, ref ComputedStyle parentStyle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(parentStyle);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ApplyGlobalKeyword_Private_Boolean_StylePropertyReader_byref_ComputedStyle_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001FBE RID: 8126 RVA: 0x00094C64 File Offset: 0x00092E64
		[CallerCount(0)]
		public unsafe bool ApplyGlobalKeyword(UnityEngine.UIElements.StyleSheets.StylePropertyId id, StyleKeyword keyword, ref ComputedStyle parentStyle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref keyword;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(parentStyle);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ApplyGlobalKeyword_Private_Boolean_StylePropertyId_StyleKeyword_byref_ComputedStyle_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001FBF RID: 8127 RVA: 0x00094CF8 File Offset: 0x00092EF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 655313, XrefRangeEnd = 655320, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveCustomStyleProperty(UnityEngine.UIElements.StyleSheets.StylePropertyReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_RemoveCustomStyleProperty_Private_Void_StylePropertyReader_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001FC0 RID: 8128 RVA: 0x00094D58 File Offset: 0x00092F58
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 655332, RefRangeEnd = 655333, XrefRangeStart = 655320, XrefRangeEnd = 655332, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyCustomStyleProperty(UnityEngine.UIElements.StyleSheets.StylePropertyReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ApplyCustomStyleProperty_Private_Void_StylePropertyReader_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001FC1 RID: 8129 RVA: 0x00094DB8 File Offset: 0x00092FB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 655333, XrefRangeEnd = 655338, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyAllPropertyInitial()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ApplyAllPropertyInitial_Private_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001FC2 RID: 8130 RVA: 0x00094E00 File Offset: 0x00093000
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 655338, XrefRangeEnd = 655339, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ResetComputedTransitions()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ResetComputedTransitions_Private_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001FC3 RID: 8131 RVA: 0x00094E48 File Offset: 0x00093048
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 655436, RefRangeEnd = 655437, XrefRangeStart = 655339, XrefRangeEnd = 655436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static VersionChangeType CompareChanges(ref ComputedStyle x, ref ComputedStyle y)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(x);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(y);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_CompareChanges_Public_Static_VersionChangeType_byref_ComputedStyle_byref_ComputedStyle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001FC4 RID: 8132 RVA: 0x00094EBC File Offset: 0x000930BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 655451, RefRangeEnd = 655452, XrefRangeStart = 655437, XrefRangeEnd = 655451, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool StartAnimationInlineTranslate(VisualElement element, ref ComputedStyle computedStyle, StyleTranslate translate, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(computedStyle);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref translate;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_StartAnimationInlineTranslate_Public_Static_Boolean_VisualElement_byref_ComputedStyle_StyleTranslate_Int32_Int32_Func_2_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x06001FC5 RID: 8133 RVA: 0x00094F80 File Offset: 0x00093180
		public unsafe Align alignContent
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 655452, XrefRangeEnd = 655455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_alignContent_Public_get_Align_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x06001FC6 RID: 8134 RVA: 0x00094FD8 File Offset: 0x000931D8
		public unsafe Align alignItems
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 655455, XrefRangeEnd = 655458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_alignItems_Public_get_Align_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x06001FC7 RID: 8135 RVA: 0x00095030 File Offset: 0x00093230
		public unsafe Align alignSelf
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 655458, XrefRangeEnd = 655461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_alignSelf_Public_get_Align_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x06001FC8 RID: 8136 RVA: 0x00095088 File Offset: 0x00093288
		public unsafe Color backgroundColor
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 655464, RefRangeEnd = 655467, XrefRangeStart = 655461, XrefRangeEnd = 655464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_backgroundColor_Public_get_Color_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x06001FC9 RID: 8137 RVA: 0x000950E0 File Offset: 0x000932E0
		public unsafe Background backgroundImage
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 655470, RefRangeEnd = 655472, XrefRangeStart = 655467, XrefRangeEnd = 655470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_backgroundImage_Public_get_Background_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Background(intPtr);
			}
		}

		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x06001FCA RID: 8138 RVA: 0x00095130 File Offset: 0x00093330
		public unsafe Color borderBottomColor
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 655475, RefRangeEnd = 655476, XrefRangeStart = 655472, XrefRangeEnd = 655475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_borderBottomColor_Public_get_Color_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009B5 RID: 2485
		// (get) Token: 0x06001FCB RID: 8139 RVA: 0x00095188 File Offset: 0x00093388
		public unsafe Length borderBottomLeftRadius
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 655479, RefRangeEnd = 655481, XrefRangeStart = 655476, XrefRangeEnd = 655479, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_borderBottomLeftRadius_Public_get_Length_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009B6 RID: 2486
		// (get) Token: 0x06001FCC RID: 8140 RVA: 0x000951E0 File Offset: 0x000933E0
		public unsafe Length borderBottomRightRadius
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 655484, RefRangeEnd = 655486, XrefRangeStart = 655481, XrefRangeEnd = 655484, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_borderBottomRightRadius_Public_get_Length_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009B7 RID: 2487
		// (get) Token: 0x06001FCD RID: 8141 RVA: 0x00095238 File Offset: 0x00093438
		public unsafe float borderBottomWidth
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 655489, RefRangeEnd = 655490, XrefRangeStart = 655486, XrefRangeEnd = 655489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_borderBottomWidth_Public_get_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x06001FCE RID: 8142 RVA: 0x00095290 File Offset: 0x00093490
		public unsafe Color borderLeftColor
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 655493, RefRangeEnd = 655494, XrefRangeStart = 655490, XrefRangeEnd = 655493, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_borderLeftColor_Public_get_Color_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x06001FCF RID: 8143 RVA: 0x000952E8 File Offset: 0x000934E8
		public unsafe float borderLeftWidth
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 655497, RefRangeEnd = 655498, XrefRangeStart = 655494, XrefRangeEnd = 655497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_borderLeftWidth_Public_get_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x06001FD0 RID: 8144 RVA: 0x00095340 File Offset: 0x00093540
		public unsafe Color borderRightColor
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 655501, RefRangeEnd = 655502, XrefRangeStart = 655498, XrefRangeEnd = 655501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_borderRightColor_Public_get_Color_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x06001FD1 RID: 8145 RVA: 0x00095398 File Offset: 0x00093598
		public unsafe float borderRightWidth
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 655505, RefRangeEnd = 655506, XrefRangeStart = 655502, XrefRangeEnd = 655505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_borderRightWidth_Public_get_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x06001FD2 RID: 8146 RVA: 0x000953F0 File Offset: 0x000935F0
		public unsafe Color borderTopColor
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 655509, RefRangeEnd = 655510, XrefRangeStart = 655506, XrefRangeEnd = 655509, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_borderTopColor_Public_get_Color_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x06001FD3 RID: 8147 RVA: 0x00095448 File Offset: 0x00093648
		public unsafe Length borderTopLeftRadius
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 655513, RefRangeEnd = 655515, XrefRangeStart = 655510, XrefRangeEnd = 655513, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_borderTopLeftRadius_Public_get_Length_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x06001FD4 RID: 8148 RVA: 0x000954A0 File Offset: 0x000936A0
		public unsafe Length borderTopRightRadius
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 655518, RefRangeEnd = 655520, XrefRangeStart = 655515, XrefRangeEnd = 655518, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_borderTopRightRadius_Public_get_Length_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x06001FD5 RID: 8149 RVA: 0x000954F8 File Offset: 0x000936F8
		public unsafe float borderTopWidth
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 655523, RefRangeEnd = 655524, XrefRangeStart = 655520, XrefRangeEnd = 655523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_borderTopWidth_Public_get_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x06001FD6 RID: 8150 RVA: 0x00095550 File Offset: 0x00093750
		public unsafe Length bottom
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 655527, RefRangeEnd = 655528, XrefRangeStart = 655524, XrefRangeEnd = 655527, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_bottom_Public_get_Length_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x06001FD7 RID: 8151 RVA: 0x000955A8 File Offset: 0x000937A8
		public unsafe Color color
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 655531, RefRangeEnd = 655533, XrefRangeStart = 655528, XrefRangeEnd = 655531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_color_Public_get_Color_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x06001FD8 RID: 8152 RVA: 0x00095600 File Offset: 0x00093800
		public unsafe Cursor cursor
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 655536, RefRangeEnd = 655538, XrefRangeStart = 655533, XrefRangeEnd = 655536, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_cursor_Public_get_Cursor_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new Cursor(intPtr);
			}
		}

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x06001FD9 RID: 8153 RVA: 0x00095650 File Offset: 0x00093850
		public unsafe DisplayStyle display
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 655541, RefRangeEnd = 655543, XrefRangeStart = 655538, XrefRangeEnd = 655541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_display_Public_get_DisplayStyle_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009C4 RID: 2500
		// (get) Token: 0x06001FDA RID: 8154 RVA: 0x000956A8 File Offset: 0x000938A8
		public unsafe Length flexBasis
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 655546, RefRangeEnd = 655547, XrefRangeStart = 655543, XrefRangeEnd = 655546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_flexBasis_Public_get_Length_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009C5 RID: 2501
		// (get) Token: 0x06001FDB RID: 8155 RVA: 0x00095700 File Offset: 0x00093900
		public unsafe FlexDirection flexDirection
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 655550, RefRangeEnd = 655552, XrefRangeStart = 655547, XrefRangeEnd = 655550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_flexDirection_Public_get_FlexDirection_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009C6 RID: 2502
		// (get) Token: 0x06001FDC RID: 8156 RVA: 0x00095758 File Offset: 0x00093958
		public unsafe float flexGrow
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 655555, RefRangeEnd = 655557, XrefRangeStart = 655552, XrefRangeEnd = 655555, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_flexGrow_Public_get_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x06001FDD RID: 8157 RVA: 0x000957B0 File Offset: 0x000939B0
		public unsafe float flexShrink
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 655560, RefRangeEnd = 655562, XrefRangeStart = 655557, XrefRangeEnd = 655560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_flexShrink_Public_get_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x06001FDE RID: 8158 RVA: 0x00095808 File Offset: 0x00093A08
		public unsafe Wrap flexWrap
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 655562, XrefRangeEnd = 655565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_flexWrap_Public_get_Wrap_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x06001FDF RID: 8159 RVA: 0x00095860 File Offset: 0x00093A60
		public unsafe Length fontSize
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 655568, RefRangeEnd = 655572, XrefRangeStart = 655565, XrefRangeEnd = 655568, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_fontSize_Public_get_Length_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x06001FE0 RID: 8160 RVA: 0x000958B8 File Offset: 0x00093AB8
		public unsafe Length height
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 655575, RefRangeEnd = 655576, XrefRangeStart = 655572, XrefRangeEnd = 655575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_height_Public_get_Length_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x06001FE1 RID: 8161 RVA: 0x00095910 File Offset: 0x00093B10
		public unsafe Justify justifyContent
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 655576, XrefRangeEnd = 655579, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_justifyContent_Public_get_Justify_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x06001FE2 RID: 8162 RVA: 0x00095968 File Offset: 0x00093B68
		public unsafe Length left
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 655582, RefRangeEnd = 655583, XrefRangeStart = 655579, XrefRangeEnd = 655582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_left_Public_get_Length_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x06001FE3 RID: 8163 RVA: 0x000959C0 File Offset: 0x00093BC0
		public unsafe Length letterSpacing
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 655586, RefRangeEnd = 655587, XrefRangeStart = 655583, XrefRangeEnd = 655586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_letterSpacing_Public_get_Length_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x06001FE4 RID: 8164 RVA: 0x00095A18 File Offset: 0x00093C18
		public unsafe Length marginBottom
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 655590, RefRangeEnd = 655593, XrefRangeStart = 655587, XrefRangeEnd = 655590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_marginBottom_Public_get_Length_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x06001FE5 RID: 8165 RVA: 0x00095A70 File Offset: 0x00093C70
		public unsafe Length marginLeft
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 655596, RefRangeEnd = 655599, XrefRangeStart = 655593, XrefRangeEnd = 655596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_marginLeft_Public_get_Length_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x06001FE6 RID: 8166 RVA: 0x00095AC8 File Offset: 0x00093CC8
		public unsafe Length marginRight
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 655602, RefRangeEnd = 655605, XrefRangeStart = 655599, XrefRangeEnd = 655602, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_marginRight_Public_get_Length_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x06001FE7 RID: 8167 RVA: 0x00095B20 File Offset: 0x00093D20
		public unsafe Length marginTop
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 655608, RefRangeEnd = 655611, XrefRangeStart = 655605, XrefRangeEnd = 655608, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_marginTop_Public_get_Length_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009D2 RID: 2514
		// (get) Token: 0x06001FE8 RID: 8168 RVA: 0x00095B78 File Offset: 0x00093D78
		public unsafe Length maxHeight
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 655614, RefRangeEnd = 655615, XrefRangeStart = 655611, XrefRangeEnd = 655614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_maxHeight_Public_get_Length_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009D3 RID: 2515
		// (get) Token: 0x06001FE9 RID: 8169 RVA: 0x00095BD0 File Offset: 0x00093DD0
		public unsafe Length maxWidth
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 655615, XrefRangeEnd = 655618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_maxWidth_Public_get_Length_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009D4 RID: 2516
		// (get) Token: 0x06001FEA RID: 8170 RVA: 0x00095C28 File Offset: 0x00093E28
		public unsafe Length minHeight
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 655621, RefRangeEnd = 655622, XrefRangeStart = 655618, XrefRangeEnd = 655621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_minHeight_Public_get_Length_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009D5 RID: 2517
		// (get) Token: 0x06001FEB RID: 8171 RVA: 0x00095C80 File Offset: 0x00093E80
		public unsafe Length minWidth
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 655625, RefRangeEnd = 655627, XrefRangeStart = 655622, XrefRangeEnd = 655625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_minWidth_Public_get_Length_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009D6 RID: 2518
		// (get) Token: 0x06001FEC RID: 8172 RVA: 0x00095CD8 File Offset: 0x00093ED8
		public unsafe float opacity
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 655630, RefRangeEnd = 655631, XrefRangeStart = 655627, XrefRangeEnd = 655630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_opacity_Public_get_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009D7 RID: 2519
		// (get) Token: 0x06001FED RID: 8173 RVA: 0x00095D30 File Offset: 0x00093F30
		public unsafe OverflowInternal overflow
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 655634, RefRangeEnd = 655641, XrefRangeStart = 655631, XrefRangeEnd = 655634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_overflow_Public_get_OverflowInternal_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009D8 RID: 2520
		// (get) Token: 0x06001FEE RID: 8174 RVA: 0x00095D88 File Offset: 0x00093F88
		public unsafe Length paddingBottom
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 655644, RefRangeEnd = 655647, XrefRangeStart = 655641, XrefRangeEnd = 655644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_paddingBottom_Public_get_Length_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009D9 RID: 2521
		// (get) Token: 0x06001FEF RID: 8175 RVA: 0x00095DE0 File Offset: 0x00093FE0
		public unsafe Length paddingLeft
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 655650, RefRangeEnd = 655653, XrefRangeStart = 655647, XrefRangeEnd = 655650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_paddingLeft_Public_get_Length_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009DA RID: 2522
		// (get) Token: 0x06001FF0 RID: 8176 RVA: 0x00095E38 File Offset: 0x00094038
		public unsafe Length paddingRight
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 655656, RefRangeEnd = 655659, XrefRangeStart = 655653, XrefRangeEnd = 655656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_paddingRight_Public_get_Length_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009DB RID: 2523
		// (get) Token: 0x06001FF1 RID: 8177 RVA: 0x00095E90 File Offset: 0x00094090
		public unsafe Length paddingTop
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 655662, RefRangeEnd = 655665, XrefRangeStart = 655659, XrefRangeEnd = 655662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_paddingTop_Public_get_Length_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009DC RID: 2524
		// (get) Token: 0x06001FF2 RID: 8178 RVA: 0x00095EE8 File Offset: 0x000940E8
		public unsafe Position position
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 655668, RefRangeEnd = 655669, XrefRangeStart = 655665, XrefRangeEnd = 655668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_position_Public_get_Position_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009DD RID: 2525
		// (get) Token: 0x06001FF3 RID: 8179 RVA: 0x00095F40 File Offset: 0x00094140
		public unsafe Length right
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 655672, RefRangeEnd = 655673, XrefRangeStart = 655669, XrefRangeEnd = 655672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_right_Public_get_Length_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009DE RID: 2526
		// (get) Token: 0x06001FF4 RID: 8180 RVA: 0x00095F98 File Offset: 0x00094198
		public unsafe Rotate rotate
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 655676, RefRangeEnd = 655680, XrefRangeStart = 655673, XrefRangeEnd = 655676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_rotate_Public_get_Rotate_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009DF RID: 2527
		// (get) Token: 0x06001FF5 RID: 8181 RVA: 0x00095FF0 File Offset: 0x000941F0
		public unsafe Scale scale
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 655683, RefRangeEnd = 655688, XrefRangeStart = 655680, XrefRangeEnd = 655683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_scale_Public_get_Scale_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x06001FF6 RID: 8182 RVA: 0x00096048 File Offset: 0x00094248
		public unsafe TextOverflow textOverflow
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 655691, RefRangeEnd = 655695, XrefRangeStart = 655688, XrefRangeEnd = 655691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_textOverflow_Public_get_TextOverflow_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x06001FF7 RID: 8183 RVA: 0x000960A0 File Offset: 0x000942A0
		public unsafe TextShadow textShadow
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 655698, RefRangeEnd = 655701, XrefRangeStart = 655695, XrefRangeEnd = 655698, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_textShadow_Public_get_TextShadow_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x06001FF8 RID: 8184 RVA: 0x000960F8 File Offset: 0x000942F8
		public unsafe Length top
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 655704, RefRangeEnd = 655705, XrefRangeStart = 655701, XrefRangeEnd = 655704, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_top_Public_get_Length_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x06001FF9 RID: 8185 RVA: 0x00096150 File Offset: 0x00094350
		public unsafe TransformOrigin transformOrigin
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 655708, RefRangeEnd = 655709, XrefRangeStart = 655705, XrefRangeEnd = 655708, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_transformOrigin_Public_get_TransformOrigin_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x06001FFA RID: 8186 RVA: 0x000961A8 File Offset: 0x000943A8
		public unsafe List<TimeValue> transitionDelay
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 655712, RefRangeEnd = 655716, XrefRangeStart = 655709, XrefRangeEnd = 655712, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_transitionDelay_Public_get_List_1_TimeValue_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<TimeValue>>(intPtr3) : null;
			}
		}

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x06001FFB RID: 8187 RVA: 0x00096204 File Offset: 0x00094404
		public unsafe List<TimeValue> transitionDuration
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 655719, RefRangeEnd = 655723, XrefRangeStart = 655716, XrefRangeEnd = 655719, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_transitionDuration_Public_get_List_1_TimeValue_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<TimeValue>>(intPtr3) : null;
			}
		}

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x06001FFC RID: 8188 RVA: 0x00096260 File Offset: 0x00094460
		public unsafe List<StylePropertyName> transitionProperty
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 655726, RefRangeEnd = 655730, XrefRangeStart = 655723, XrefRangeEnd = 655726, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_transitionProperty_Public_get_List_1_StylePropertyName_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<StylePropertyName>>(intPtr3) : null;
			}
		}

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x06001FFD RID: 8189 RVA: 0x000962BC File Offset: 0x000944BC
		public unsafe List<EasingFunction> transitionTimingFunction
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 655733, RefRangeEnd = 655735, XrefRangeStart = 655730, XrefRangeEnd = 655733, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_transitionTimingFunction_Public_get_List_1_EasingFunction_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<List<EasingFunction>>(intPtr3) : null;
			}
		}

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x06001FFE RID: 8190 RVA: 0x00096318 File Offset: 0x00094518
		public unsafe Translate translate
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 655738, RefRangeEnd = 655739, XrefRangeStart = 655735, XrefRangeEnd = 655738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_translate_Public_get_Translate_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x06001FFF RID: 8191 RVA: 0x00096370 File Offset: 0x00094570
		public unsafe Color unityBackgroundImageTintColor
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 655742, RefRangeEnd = 655744, XrefRangeStart = 655739, XrefRangeEnd = 655742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_unityBackgroundImageTintColor_Public_get_Color_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x06002000 RID: 8192 RVA: 0x000963C8 File Offset: 0x000945C8
		public unsafe ScaleMode unityBackgroundScaleMode
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 655747, RefRangeEnd = 655751, XrefRangeStart = 655744, XrefRangeEnd = 655747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_unityBackgroundScaleMode_Public_get_ScaleMode_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x06002001 RID: 8193 RVA: 0x00096420 File Offset: 0x00094620
		public unsafe Font unityFont
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 655754, RefRangeEnd = 655758, XrefRangeStart = 655751, XrefRangeEnd = 655754, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_unityFont_Public_get_Font_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Font>(intPtr3) : null;
			}
		}

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x06002002 RID: 8194 RVA: 0x0009647C File Offset: 0x0009467C
		public unsafe FontDefinition unityFontDefinition
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 655761, RefRangeEnd = 655768, XrefRangeStart = 655758, XrefRangeEnd = 655761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_unityFontDefinition_Public_get_FontDefinition_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new FontDefinition(intPtr);
			}
		}

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x06002003 RID: 8195 RVA: 0x000964CC File Offset: 0x000946CC
		public unsafe FontStyle unityFontStyleAndWeight
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 655771, RefRangeEnd = 655774, XrefRangeStart = 655768, XrefRangeEnd = 655771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_unityFontStyleAndWeight_Public_get_FontStyle_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x06002004 RID: 8196 RVA: 0x00096524 File Offset: 0x00094724
		public unsafe OverflowClipBox unityOverflowClipBox
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 655777, RefRangeEnd = 655779, XrefRangeStart = 655774, XrefRangeEnd = 655777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_unityOverflowClipBox_Public_get_OverflowClipBox_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x06002005 RID: 8197 RVA: 0x0009657C File Offset: 0x0009477C
		public unsafe Length unityParagraphSpacing
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 655782, RefRangeEnd = 655783, XrefRangeStart = 655779, XrefRangeEnd = 655782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_unityParagraphSpacing_Public_get_Length_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x06002006 RID: 8198 RVA: 0x000965D4 File Offset: 0x000947D4
		public unsafe int unitySliceBottom
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 655786, RefRangeEnd = 655788, XrefRangeStart = 655783, XrefRangeEnd = 655786, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_unitySliceBottom_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x06002007 RID: 8199 RVA: 0x0009662C File Offset: 0x0009482C
		public unsafe int unitySliceLeft
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 655791, RefRangeEnd = 655794, XrefRangeStart = 655788, XrefRangeEnd = 655791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_unitySliceLeft_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x06002008 RID: 8200 RVA: 0x00096684 File Offset: 0x00094884
		public unsafe int unitySliceRight
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 655797, RefRangeEnd = 655800, XrefRangeStart = 655794, XrefRangeEnd = 655797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_unitySliceRight_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009F3 RID: 2547
		// (get) Token: 0x06002009 RID: 8201 RVA: 0x000966DC File Offset: 0x000948DC
		public unsafe int unitySliceTop
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 655803, RefRangeEnd = 655805, XrefRangeStart = 655800, XrefRangeEnd = 655803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_unitySliceTop_Public_get_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009F4 RID: 2548
		// (get) Token: 0x0600200A RID: 8202 RVA: 0x00096734 File Offset: 0x00094934
		public unsafe TextAnchor unityTextAlign
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 655808, RefRangeEnd = 655811, XrefRangeStart = 655805, XrefRangeEnd = 655808, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_unityTextAlign_Public_get_TextAnchor_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x0600200B RID: 8203 RVA: 0x0009678C File Offset: 0x0009498C
		public unsafe Color unityTextOutlineColor
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 655814, RefRangeEnd = 655815, XrefRangeStart = 655811, XrefRangeEnd = 655814, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_unityTextOutlineColor_Public_get_Color_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009F6 RID: 2550
		// (get) Token: 0x0600200C RID: 8204 RVA: 0x000967E4 File Offset: 0x000949E4
		public unsafe float unityTextOutlineWidth
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 655818, RefRangeEnd = 655819, XrefRangeStart = 655815, XrefRangeEnd = 655818, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_unityTextOutlineWidth_Public_get_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009F7 RID: 2551
		// (get) Token: 0x0600200D RID: 8205 RVA: 0x0009683C File Offset: 0x00094A3C
		public unsafe TextOverflowPosition unityTextOverflowPosition
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 655822, RefRangeEnd = 655823, XrefRangeStart = 655819, XrefRangeEnd = 655822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_unityTextOverflowPosition_Public_get_TextOverflowPosition_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009F8 RID: 2552
		// (get) Token: 0x0600200E RID: 8206 RVA: 0x00096894 File Offset: 0x00094A94
		public unsafe Visibility visibility
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 655826, RefRangeEnd = 655827, XrefRangeStart = 655823, XrefRangeEnd = 655826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_visibility_Public_get_Visibility_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x0600200F RID: 8207 RVA: 0x000968EC File Offset: 0x00094AEC
		public unsafe WhiteSpace whiteSpace
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 655830, RefRangeEnd = 655838, XrefRangeStart = 655827, XrefRangeEnd = 655830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_whiteSpace_Public_get_WhiteSpace_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x06002010 RID: 8208 RVA: 0x00096944 File Offset: 0x00094B44
		public unsafe Length width
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 655841, RefRangeEnd = 655842, XrefRangeStart = 655838, XrefRangeEnd = 655841, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_width_Public_get_Length_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x06002011 RID: 8209 RVA: 0x0009699C File Offset: 0x00094B9C
		public unsafe Length wordSpacing
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 655845, RefRangeEnd = 655846, XrefRangeStart = 655842, XrefRangeEnd = 655845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_get_wordSpacing_Public_get_Length_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002012 RID: 8210 RVA: 0x000969F4 File Offset: 0x00094BF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 655874, RefRangeEnd = 655875, XrefRangeStart = 655846, XrefRangeEnd = 655874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ComputedStyle Create(ref ComputedStyle parentStyle)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(parentStyle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_Create_Public_Static_ComputedStyle_byref_ComputedStyle_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new ComputedStyle(intPtr);
			}
		}

		// Token: 0x06002013 RID: 8211 RVA: 0x00096A48 File Offset: 0x00094C48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 655875, XrefRangeEnd = 655899, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ComputedStyle CreateInitial()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_CreateInitial_Public_Static_ComputedStyle_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ComputedStyle(intPtr);
		}

		// Token: 0x06002014 RID: 8212 RVA: 0x00096A84 File Offset: 0x00094C84
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 655917, RefRangeEnd = 655919, XrefRangeStart = 655899, XrefRangeEnd = 655917, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ComputedStyle Acquire()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_Acquire_Public_ComputedStyle_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return new ComputedStyle(intPtr);
		}

		// Token: 0x06002015 RID: 8213 RVA: 0x00096AD4 File Offset: 0x00094CD4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 655937, RefRangeEnd = 655938, XrefRangeStart = 655919, XrefRangeEnd = 655937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Release()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_Release_Public_Void_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002016 RID: 8214 RVA: 0x00096B1C File Offset: 0x00094D1C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 655959, RefRangeEnd = 655961, XrefRangeStart = 655938, XrefRangeEnd = 655959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyFrom(ref ComputedStyle other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(other);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_CopyFrom_Public_Void_byref_ComputedStyle_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002017 RID: 8215 RVA: 0x00096B7C File Offset: 0x00094D7C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 656424, RefRangeEnd = 656426, XrefRangeStart = 655961, XrefRangeEnd = 656424, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyProperties(UnityEngine.UIElements.StyleSheets.StylePropertyReader reader, ref ComputedStyle parentStyle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(parentStyle);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ApplyProperties_Public_Void_StylePropertyReader_byref_ComputedStyle_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002018 RID: 8216 RVA: 0x00096BF4 File Offset: 0x00094DF4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 656435, RefRangeEnd = 656436, XrefRangeStart = 656426, XrefRangeEnd = 656435, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyStyleValue(UnityEngine.UIElements.StyleSheets.StyleValue sv, ref ComputedStyle parentStyle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sv;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(parentStyle);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ApplyStyleValue_Public_Void_StyleValue_byref_ComputedStyle_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002019 RID: 8217 RVA: 0x00096C68 File Offset: 0x00094E68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 656455, RefRangeEnd = 656456, XrefRangeStart = 656436, XrefRangeEnd = 656455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyStyleValueManaged(UnityEngine.UIElements.StyleSheets.StyleValueManaged sv, ref ComputedStyle parentStyle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(sv));
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(parentStyle);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ApplyStyleValueManaged_Public_Void_StyleValueManaged_byref_ComputedStyle_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600201A RID: 8218 RVA: 0x00096CE4 File Offset: 0x00094EE4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 656460, RefRangeEnd = 656461, XrefRangeStart = 656456, XrefRangeEnd = 656460, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyStyleCursor(Cursor cursor)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cursor));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ApplyStyleCursor_Public_Void_Cursor_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600201B RID: 8219 RVA: 0x00096D48 File Offset: 0x00094F48
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 656464, RefRangeEnd = 656465, XrefRangeStart = 656461, XrefRangeEnd = 656464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyStyleTextShadow(TextShadow st)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref st;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ApplyStyleTextShadow_Public_Void_TextShadow_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600201C RID: 8220 RVA: 0x00096DA4 File Offset: 0x00094FA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 656465, XrefRangeEnd = 656487, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyFromComputedStyle(UnityEngine.UIElements.StyleSheets.StylePropertyId id, ref ComputedStyle other)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(other);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ApplyFromComputedStyle_Public_Void_StylePropertyId_byref_ComputedStyle_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600201D RID: 8221 RVA: 0x00096E18 File Offset: 0x00095018
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 656498, RefRangeEnd = 656500, XrefRangeStart = 656487, XrefRangeEnd = 656498, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyPropertyAnimation(VisualElement ve, UnityEngine.UIElements.StyleSheets.StylePropertyId id, Length newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_Length_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600201E RID: 8222 RVA: 0x00096E9C File Offset: 0x0009509C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 656510, RefRangeEnd = 656512, XrefRangeStart = 656500, XrefRangeEnd = 656510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyPropertyAnimation(VisualElement ve, UnityEngine.UIElements.StyleSheets.StylePropertyId id, float newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_Single_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600201F RID: 8223 RVA: 0x00096F20 File Offset: 0x00095120
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 656588, RefRangeEnd = 656590, XrefRangeStart = 656512, XrefRangeEnd = 656588, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyPropertyAnimation(VisualElement ve, UnityEngine.UIElements.StyleSheets.StylePropertyId id, int newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_Int32_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002020 RID: 8224 RVA: 0x00096FA4 File Offset: 0x000951A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 656611, RefRangeEnd = 656613, XrefRangeStart = 656590, XrefRangeEnd = 656611, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyPropertyAnimation(VisualElement ve, UnityEngine.UIElements.StyleSheets.StylePropertyId id, Color newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_Color_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002021 RID: 8225 RVA: 0x00097028 File Offset: 0x00095228
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 656618, RefRangeEnd = 656620, XrefRangeStart = 656613, XrefRangeEnd = 656618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyPropertyAnimation(VisualElement ve, UnityEngine.UIElements.StyleSheets.StylePropertyId id, Background newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(newValue));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_Background_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002022 RID: 8226 RVA: 0x000970B8 File Offset: 0x000952B8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 656625, RefRangeEnd = 656627, XrefRangeStart = 656620, XrefRangeEnd = 656625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyPropertyAnimation(VisualElement ve, UnityEngine.UIElements.StyleSheets.StylePropertyId id, Font newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(newValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_Font_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002023 RID: 8227 RVA: 0x00097144 File Offset: 0x00095344
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 656632, RefRangeEnd = 656634, XrefRangeStart = 656627, XrefRangeEnd = 656632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyPropertyAnimation(VisualElement ve, UnityEngine.UIElements.StyleSheets.StylePropertyId id, FontDefinition newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(newValue));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_FontDefinition_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002024 RID: 8228 RVA: 0x000971D4 File Offset: 0x000953D4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 656638, RefRangeEnd = 656640, XrefRangeStart = 656634, XrefRangeEnd = 656638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyPropertyAnimation(VisualElement ve, UnityEngine.UIElements.StyleSheets.StylePropertyId id, TextShadow newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_TextShadow_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002025 RID: 8229 RVA: 0x00097258 File Offset: 0x00095458
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 656644, RefRangeEnd = 656646, XrefRangeStart = 656640, XrefRangeEnd = 656644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyPropertyAnimation(VisualElement ve, UnityEngine.UIElements.StyleSheets.StylePropertyId id, Translate newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_Translate_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002026 RID: 8230 RVA: 0x000972DC File Offset: 0x000954DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 656650, RefRangeEnd = 656652, XrefRangeStart = 656646, XrefRangeEnd = 656650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyPropertyAnimation(VisualElement ve, UnityEngine.UIElements.StyleSheets.StylePropertyId id, TransformOrigin newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_TransformOrigin_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002027 RID: 8231 RVA: 0x00097360 File Offset: 0x00095560
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 656656, RefRangeEnd = 656658, XrefRangeStart = 656652, XrefRangeEnd = 656656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyPropertyAnimation(VisualElement ve, UnityEngine.UIElements.StyleSheets.StylePropertyId id, Rotate newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_Rotate_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002028 RID: 8232 RVA: 0x000973E4 File Offset: 0x000955E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 656662, RefRangeEnd = 656664, XrefRangeStart = 656658, XrefRangeEnd = 656662, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyPropertyAnimation(VisualElement ve, UnityEngine.UIElements.StyleSheets.StylePropertyId id, Scale newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref newValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_Scale_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002029 RID: 8233 RVA: 0x00097468 File Offset: 0x00095668
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 657426, RefRangeEnd = 657429, XrefRangeStart = 656664, XrefRangeEnd = 657426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool StartAnimation(VisualElement element, UnityEngine.UIElements.StyleSheets.StylePropertyId id, ref ComputedStyle oldStyle, ref ComputedStyle newStyle, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(oldStyle);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(newStyle);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_StartAnimation_Public_Static_Boolean_VisualElement_StylePropertyId_byref_ComputedStyle_byref_ComputedStyle_Int32_Int32_Func_2_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600202A RID: 8234 RVA: 0x00097544 File Offset: 0x00095744
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 657724, RefRangeEnd = 657725, XrefRangeStart = 657429, XrefRangeEnd = 657724, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool StartAnimationAllProperty(VisualElement element, ref ComputedStyle oldStyle, ref ComputedStyle newStyle, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(oldStyle);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(newStyle);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_StartAnimationAllProperty_Public_Static_Boolean_VisualElement_byref_ComputedStyle_byref_ComputedStyle_Int32_Int32_Func_2_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600202B RID: 8235 RVA: 0x0009760C File Offset: 0x0009580C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 658414, RefRangeEnd = 658415, XrefRangeStart = 657725, XrefRangeEnd = 658414, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool StartAnimationInline(VisualElement element, UnityEngine.UIElements.StyleSheets.StylePropertyId id, ref ComputedStyle computedStyle, UnityEngine.UIElements.StyleSheets.StyleValue sv, int durationMs, int delayMs, Func<float, float> easingCurve)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(element);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref id;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(computedStyle);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sv;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref durationMs;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delayMs;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(easingCurve);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_StartAnimationInline_Public_Static_Boolean_VisualElement_StylePropertyId_byref_ComputedStyle_StyleValue_Int32_Int32_Func_2_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600202C RID: 8236 RVA: 0x000976E4 File Offset: 0x000958E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 658418, RefRangeEnd = 658419, XrefRangeStart = 658415, XrefRangeEnd = 658418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyStyleTransformOrigin(TransformOrigin st)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref st;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ApplyStyleTransformOrigin_Public_Void_TransformOrigin_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600202D RID: 8237 RVA: 0x00097740 File Offset: 0x00095940
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 658422, RefRangeEnd = 658423, XrefRangeStart = 658419, XrefRangeEnd = 658422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyStyleTranslate(Translate translateValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref translateValue;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ApplyStyleTranslate_Public_Void_Translate_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600202E RID: 8238 RVA: 0x0009779C File Offset: 0x0009599C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 658426, RefRangeEnd = 658427, XrefRangeStart = 658423, XrefRangeEnd = 658426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyStyleRotate(Rotate rotateValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref rotateValue;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ApplyStyleRotate_Public_Void_Rotate_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600202F RID: 8239 RVA: 0x000977F8 File Offset: 0x000959F8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 658430, RefRangeEnd = 658431, XrefRangeStart = 658427, XrefRangeEnd = 658430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyStyleScale(Scale scaleValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref scaleValue;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ApplyStyleScale_Public_Void_Scale_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002030 RID: 8240 RVA: 0x00097854 File Offset: 0x00095A54
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 658438, RefRangeEnd = 658440, XrefRangeStart = 658431, XrefRangeEnd = 658438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyInitialValue(UnityEngine.UIElements.StyleSheets.StylePropertyReader reader)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ApplyInitialValue_Public_Void_StylePropertyReader_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002031 RID: 8241 RVA: 0x000978B4 File Offset: 0x00095AB4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 658458, RefRangeEnd = 658460, XrefRangeStart = 658440, XrefRangeEnd = 658458, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyInitialValue(UnityEngine.UIElements.StyleSheets.StylePropertyId id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ApplyInitialValue_Public_Void_StylePropertyId_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06002032 RID: 8242 RVA: 0x00097910 File Offset: 0x00095B10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 658460, XrefRangeEnd = 658467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyUnsetValue(UnityEngine.UIElements.StyleSheets.StylePropertyReader reader, ref ComputedStyle parentStyle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(reader);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(parentStyle);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ApplyUnsetValue_Public_Void_StylePropertyReader_byref_ComputedStyle_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002033 RID: 8243 RVA: 0x00097988 File Offset: 0x00095B88
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 658473, RefRangeEnd = 658474, XrefRangeStart = 658467, XrefRangeEnd = 658473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyUnsetValue(UnityEngine.UIElements.StyleSheets.StylePropertyId id, ref ComputedStyle parentStyle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(parentStyle);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ComputedStyle.NativeMethodInfoPtr_ApplyUnsetValue_Public_Void_StylePropertyId_byref_ComputedStyle_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06002034 RID: 8244 RVA: 0x000979FC File Offset: 0x00095BFC
		// Note: this type is marked as 'beforefieldinit'.
		static ComputedStyle()
		{
			Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "ComputedStyle");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr);
			ComputedStyle.NativeFieldInfoPtr_inheritedData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, "inheritedData");
			ComputedStyle.NativeFieldInfoPtr_layoutData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, "layoutData");
			ComputedStyle.NativeFieldInfoPtr_rareData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, "rareData");
			ComputedStyle.NativeFieldInfoPtr_transformData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, "transformData");
			ComputedStyle.NativeFieldInfoPtr_transitionData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, "transitionData");
			ComputedStyle.NativeFieldInfoPtr_visualData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, "visualData");
			ComputedStyle.NativeFieldInfoPtr_yogaNode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, "yogaNode");
			ComputedStyle.NativeFieldInfoPtr_customProperties = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, "customProperties");
			ComputedStyle.NativeFieldInfoPtr_matchingRulesHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, "matchingRulesHash");
			ComputedStyle.NativeFieldInfoPtr_dpiScaling = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, "dpiScaling");
			ComputedStyle.NativeFieldInfoPtr_computedTransitions = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, "computedTransitions");
			ComputedStyle.NativeMethodInfoPtr_get_customPropertiesCount_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666945);
			ComputedStyle.NativeMethodInfoPtr_get_hasTransition_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666946);
			ComputedStyle.NativeMethodInfoPtr_FinalizeApply_Public_Void_byref_ComputedStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666947);
			ComputedStyle.NativeMethodInfoPtr_SyncWithLayout_Public_Void_YogaNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666948);
			ComputedStyle.NativeMethodInfoPtr_ApplyGlobalKeyword_Private_Boolean_StylePropertyReader_byref_ComputedStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666949);
			ComputedStyle.NativeMethodInfoPtr_ApplyGlobalKeyword_Private_Boolean_StylePropertyId_StyleKeyword_byref_ComputedStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666950);
			ComputedStyle.NativeMethodInfoPtr_RemoveCustomStyleProperty_Private_Void_StylePropertyReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666951);
			ComputedStyle.NativeMethodInfoPtr_ApplyCustomStyleProperty_Private_Void_StylePropertyReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666952);
			ComputedStyle.NativeMethodInfoPtr_ApplyAllPropertyInitial_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666953);
			ComputedStyle.NativeMethodInfoPtr_ResetComputedTransitions_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666954);
			ComputedStyle.NativeMethodInfoPtr_CompareChanges_Public_Static_VersionChangeType_byref_ComputedStyle_byref_ComputedStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666955);
			ComputedStyle.NativeMethodInfoPtr_StartAnimationInlineTranslate_Public_Static_Boolean_VisualElement_byref_ComputedStyle_StyleTranslate_Int32_Int32_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666956);
			ComputedStyle.NativeMethodInfoPtr_get_alignContent_Public_get_Align_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666957);
			ComputedStyle.NativeMethodInfoPtr_get_alignItems_Public_get_Align_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666958);
			ComputedStyle.NativeMethodInfoPtr_get_alignSelf_Public_get_Align_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666959);
			ComputedStyle.NativeMethodInfoPtr_get_backgroundColor_Public_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666960);
			ComputedStyle.NativeMethodInfoPtr_get_backgroundImage_Public_get_Background_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666961);
			ComputedStyle.NativeMethodInfoPtr_get_borderBottomColor_Public_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666962);
			ComputedStyle.NativeMethodInfoPtr_get_borderBottomLeftRadius_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666963);
			ComputedStyle.NativeMethodInfoPtr_get_borderBottomRightRadius_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666964);
			ComputedStyle.NativeMethodInfoPtr_get_borderBottomWidth_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666965);
			ComputedStyle.NativeMethodInfoPtr_get_borderLeftColor_Public_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666966);
			ComputedStyle.NativeMethodInfoPtr_get_borderLeftWidth_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666967);
			ComputedStyle.NativeMethodInfoPtr_get_borderRightColor_Public_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666968);
			ComputedStyle.NativeMethodInfoPtr_get_borderRightWidth_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666969);
			ComputedStyle.NativeMethodInfoPtr_get_borderTopColor_Public_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666970);
			ComputedStyle.NativeMethodInfoPtr_get_borderTopLeftRadius_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666971);
			ComputedStyle.NativeMethodInfoPtr_get_borderTopRightRadius_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666972);
			ComputedStyle.NativeMethodInfoPtr_get_borderTopWidth_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666973);
			ComputedStyle.NativeMethodInfoPtr_get_bottom_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666974);
			ComputedStyle.NativeMethodInfoPtr_get_color_Public_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666975);
			ComputedStyle.NativeMethodInfoPtr_get_cursor_Public_get_Cursor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666976);
			ComputedStyle.NativeMethodInfoPtr_get_display_Public_get_DisplayStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666977);
			ComputedStyle.NativeMethodInfoPtr_get_flexBasis_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666978);
			ComputedStyle.NativeMethodInfoPtr_get_flexDirection_Public_get_FlexDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666979);
			ComputedStyle.NativeMethodInfoPtr_get_flexGrow_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666980);
			ComputedStyle.NativeMethodInfoPtr_get_flexShrink_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666981);
			ComputedStyle.NativeMethodInfoPtr_get_flexWrap_Public_get_Wrap_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666982);
			ComputedStyle.NativeMethodInfoPtr_get_fontSize_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666983);
			ComputedStyle.NativeMethodInfoPtr_get_height_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666984);
			ComputedStyle.NativeMethodInfoPtr_get_justifyContent_Public_get_Justify_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666985);
			ComputedStyle.NativeMethodInfoPtr_get_left_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666986);
			ComputedStyle.NativeMethodInfoPtr_get_letterSpacing_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666987);
			ComputedStyle.NativeMethodInfoPtr_get_marginBottom_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666988);
			ComputedStyle.NativeMethodInfoPtr_get_marginLeft_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666989);
			ComputedStyle.NativeMethodInfoPtr_get_marginRight_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666990);
			ComputedStyle.NativeMethodInfoPtr_get_marginTop_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666991);
			ComputedStyle.NativeMethodInfoPtr_get_maxHeight_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666992);
			ComputedStyle.NativeMethodInfoPtr_get_maxWidth_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666993);
			ComputedStyle.NativeMethodInfoPtr_get_minHeight_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666994);
			ComputedStyle.NativeMethodInfoPtr_get_minWidth_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666995);
			ComputedStyle.NativeMethodInfoPtr_get_opacity_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666996);
			ComputedStyle.NativeMethodInfoPtr_get_overflow_Public_get_OverflowInternal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666997);
			ComputedStyle.NativeMethodInfoPtr_get_paddingBottom_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666998);
			ComputedStyle.NativeMethodInfoPtr_get_paddingLeft_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100666999);
			ComputedStyle.NativeMethodInfoPtr_get_paddingRight_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667000);
			ComputedStyle.NativeMethodInfoPtr_get_paddingTop_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667001);
			ComputedStyle.NativeMethodInfoPtr_get_position_Public_get_Position_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667002);
			ComputedStyle.NativeMethodInfoPtr_get_right_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667003);
			ComputedStyle.NativeMethodInfoPtr_get_rotate_Public_get_Rotate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667004);
			ComputedStyle.NativeMethodInfoPtr_get_scale_Public_get_Scale_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667005);
			ComputedStyle.NativeMethodInfoPtr_get_textOverflow_Public_get_TextOverflow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667006);
			ComputedStyle.NativeMethodInfoPtr_get_textShadow_Public_get_TextShadow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667007);
			ComputedStyle.NativeMethodInfoPtr_get_top_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667008);
			ComputedStyle.NativeMethodInfoPtr_get_transformOrigin_Public_get_TransformOrigin_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667009);
			ComputedStyle.NativeMethodInfoPtr_get_transitionDelay_Public_get_List_1_TimeValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667010);
			ComputedStyle.NativeMethodInfoPtr_get_transitionDuration_Public_get_List_1_TimeValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667011);
			ComputedStyle.NativeMethodInfoPtr_get_transitionProperty_Public_get_List_1_StylePropertyName_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667012);
			ComputedStyle.NativeMethodInfoPtr_get_transitionTimingFunction_Public_get_List_1_EasingFunction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667013);
			ComputedStyle.NativeMethodInfoPtr_get_translate_Public_get_Translate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667014);
			ComputedStyle.NativeMethodInfoPtr_get_unityBackgroundImageTintColor_Public_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667015);
			ComputedStyle.NativeMethodInfoPtr_get_unityBackgroundScaleMode_Public_get_ScaleMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667016);
			ComputedStyle.NativeMethodInfoPtr_get_unityFont_Public_get_Font_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667017);
			ComputedStyle.NativeMethodInfoPtr_get_unityFontDefinition_Public_get_FontDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667018);
			ComputedStyle.NativeMethodInfoPtr_get_unityFontStyleAndWeight_Public_get_FontStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667019);
			ComputedStyle.NativeMethodInfoPtr_get_unityOverflowClipBox_Public_get_OverflowClipBox_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667020);
			ComputedStyle.NativeMethodInfoPtr_get_unityParagraphSpacing_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667021);
			ComputedStyle.NativeMethodInfoPtr_get_unitySliceBottom_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667022);
			ComputedStyle.NativeMethodInfoPtr_get_unitySliceLeft_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667023);
			ComputedStyle.NativeMethodInfoPtr_get_unitySliceRight_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667024);
			ComputedStyle.NativeMethodInfoPtr_get_unitySliceTop_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667025);
			ComputedStyle.NativeMethodInfoPtr_get_unityTextAlign_Public_get_TextAnchor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667026);
			ComputedStyle.NativeMethodInfoPtr_get_unityTextOutlineColor_Public_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667027);
			ComputedStyle.NativeMethodInfoPtr_get_unityTextOutlineWidth_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667028);
			ComputedStyle.NativeMethodInfoPtr_get_unityTextOverflowPosition_Public_get_TextOverflowPosition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667029);
			ComputedStyle.NativeMethodInfoPtr_get_visibility_Public_get_Visibility_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667030);
			ComputedStyle.NativeMethodInfoPtr_get_whiteSpace_Public_get_WhiteSpace_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667031);
			ComputedStyle.NativeMethodInfoPtr_get_width_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667032);
			ComputedStyle.NativeMethodInfoPtr_get_wordSpacing_Public_get_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667033);
			ComputedStyle.NativeMethodInfoPtr_Create_Public_Static_ComputedStyle_byref_ComputedStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667034);
			ComputedStyle.NativeMethodInfoPtr_CreateInitial_Public_Static_ComputedStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667035);
			ComputedStyle.NativeMethodInfoPtr_Acquire_Public_ComputedStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667036);
			ComputedStyle.NativeMethodInfoPtr_Release_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667037);
			ComputedStyle.NativeMethodInfoPtr_CopyFrom_Public_Void_byref_ComputedStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667038);
			ComputedStyle.NativeMethodInfoPtr_ApplyProperties_Public_Void_StylePropertyReader_byref_ComputedStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667039);
			ComputedStyle.NativeMethodInfoPtr_ApplyStyleValue_Public_Void_StyleValue_byref_ComputedStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667040);
			ComputedStyle.NativeMethodInfoPtr_ApplyStyleValueManaged_Public_Void_StyleValueManaged_byref_ComputedStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667041);
			ComputedStyle.NativeMethodInfoPtr_ApplyStyleCursor_Public_Void_Cursor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667042);
			ComputedStyle.NativeMethodInfoPtr_ApplyStyleTextShadow_Public_Void_TextShadow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667043);
			ComputedStyle.NativeMethodInfoPtr_ApplyFromComputedStyle_Public_Void_StylePropertyId_byref_ComputedStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667044);
			ComputedStyle.NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_Length_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667045);
			ComputedStyle.NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667046);
			ComputedStyle.NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667047);
			ComputedStyle.NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667048);
			ComputedStyle.NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_Background_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667049);
			ComputedStyle.NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_Font_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667050);
			ComputedStyle.NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_FontDefinition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667051);
			ComputedStyle.NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_TextShadow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667052);
			ComputedStyle.NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_Translate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667053);
			ComputedStyle.NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_TransformOrigin_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667054);
			ComputedStyle.NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_Rotate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667055);
			ComputedStyle.NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_Scale_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667056);
			ComputedStyle.NativeMethodInfoPtr_StartAnimation_Public_Static_Boolean_VisualElement_StylePropertyId_byref_ComputedStyle_byref_ComputedStyle_Int32_Int32_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667057);
			ComputedStyle.NativeMethodInfoPtr_StartAnimationAllProperty_Public_Static_Boolean_VisualElement_byref_ComputedStyle_byref_ComputedStyle_Int32_Int32_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667058);
			ComputedStyle.NativeMethodInfoPtr_StartAnimationInline_Public_Static_Boolean_VisualElement_StylePropertyId_byref_ComputedStyle_StyleValue_Int32_Int32_Func_2_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667059);
			ComputedStyle.NativeMethodInfoPtr_ApplyStyleTransformOrigin_Public_Void_TransformOrigin_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667060);
			ComputedStyle.NativeMethodInfoPtr_ApplyStyleTranslate_Public_Void_Translate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667061);
			ComputedStyle.NativeMethodInfoPtr_ApplyStyleRotate_Public_Void_Rotate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667062);
			ComputedStyle.NativeMethodInfoPtr_ApplyStyleScale_Public_Void_Scale_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667063);
			ComputedStyle.NativeMethodInfoPtr_ApplyInitialValue_Public_Void_StylePropertyReader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667064);
			ComputedStyle.NativeMethodInfoPtr_ApplyInitialValue_Public_Void_StylePropertyId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667065);
			ComputedStyle.NativeMethodInfoPtr_ApplyUnsetValue_Public_Void_StylePropertyReader_byref_ComputedStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667066);
			ComputedStyle.NativeMethodInfoPtr_ApplyUnsetValue_Public_Void_StylePropertyId_byref_ComputedStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr, 100667067);
		}

		// Token: 0x06002035 RID: 8245 RVA: 0x0000679C File Offset: 0x0000499C
		public ComputedStyle(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06002036 RID: 8246 RVA: 0x000984A4 File Offset: 0x000966A4
		public ComputedStyle()
			: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ComputedStyle>.NativeClassPtr))
		{
		}

		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x06002037 RID: 8247 RVA: 0x000984B8 File Offset: 0x000966B8
		// (set) Token: 0x06002038 RID: 8248 RVA: 0x000984EA File Offset: 0x000966EA
		public StyleDataRef<InheritedData> inheritedData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputedStyle.NativeFieldInfoPtr_inheritedData);
				return new StyleDataRef<InheritedData>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StyleDataRef<InheritedData>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputedStyle.NativeFieldInfoPtr_inheritedData), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<StyleDataRef<InheritedData>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x06002039 RID: 8249 RVA: 0x00098520 File Offset: 0x00096720
		// (set) Token: 0x0600203A RID: 8250 RVA: 0x00098552 File Offset: 0x00096752
		public StyleDataRef<LayoutData> layoutData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputedStyle.NativeFieldInfoPtr_layoutData);
				return new StyleDataRef<LayoutData>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StyleDataRef<LayoutData>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputedStyle.NativeFieldInfoPtr_layoutData), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<StyleDataRef<LayoutData>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x0600203B RID: 8251 RVA: 0x00098588 File Offset: 0x00096788
		// (set) Token: 0x0600203C RID: 8252 RVA: 0x000985BA File Offset: 0x000967BA
		public StyleDataRef<RareData> rareData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputedStyle.NativeFieldInfoPtr_rareData);
				return new StyleDataRef<RareData>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StyleDataRef<RareData>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputedStyle.NativeFieldInfoPtr_rareData), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<StyleDataRef<RareData>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x0600203D RID: 8253 RVA: 0x000985F0 File Offset: 0x000967F0
		// (set) Token: 0x0600203E RID: 8254 RVA: 0x00098622 File Offset: 0x00096822
		public StyleDataRef<TransformData> transformData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputedStyle.NativeFieldInfoPtr_transformData);
				return new StyleDataRef<TransformData>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StyleDataRef<TransformData>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputedStyle.NativeFieldInfoPtr_transformData), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<StyleDataRef<TransformData>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x0600203F RID: 8255 RVA: 0x00098658 File Offset: 0x00096858
		// (set) Token: 0x06002040 RID: 8256 RVA: 0x0009868A File Offset: 0x0009688A
		public StyleDataRef<TransitionData> transitionData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputedStyle.NativeFieldInfoPtr_transitionData);
				return new StyleDataRef<TransitionData>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StyleDataRef<TransitionData>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputedStyle.NativeFieldInfoPtr_transitionData), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<StyleDataRef<TransitionData>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x06002041 RID: 8257 RVA: 0x000986C0 File Offset: 0x000968C0
		// (set) Token: 0x06002042 RID: 8258 RVA: 0x000986F2 File Offset: 0x000968F2
		public StyleDataRef<VisualData> visualData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputedStyle.NativeFieldInfoPtr_visualData);
				return new StyleDataRef<VisualData>(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StyleDataRef<VisualData>>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputedStyle.NativeFieldInfoPtr_visualData), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<StyleDataRef<VisualData>>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170009A8 RID: 2472
		// (get) Token: 0x06002043 RID: 8259 RVA: 0x00098728 File Offset: 0x00096928
		// (set) Token: 0x06002044 RID: 8260 RVA: 0x0009875C File Offset: 0x0009695C
		public unsafe YogaNode yogaNode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputedStyle.NativeFieldInfoPtr_yogaNode);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<YogaNode>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputedStyle.NativeFieldInfoPtr_yogaNode), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x06002045 RID: 8261 RVA: 0x00098784 File Offset: 0x00096984
		// (set) Token: 0x06002046 RID: 8262 RVA: 0x000987B8 File Offset: 0x000969B8
		public unsafe Dictionary<string, UnityEngine.UIElements.StyleSheets.StylePropertyValue> customProperties
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputedStyle.NativeFieldInfoPtr_customProperties);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<string, UnityEngine.UIElements.StyleSheets.StylePropertyValue>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputedStyle.NativeFieldInfoPtr_customProperties), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170009AA RID: 2474
		// (get) Token: 0x06002047 RID: 8263 RVA: 0x000987E0 File Offset: 0x000969E0
		// (set) Token: 0x06002048 RID: 8264 RVA: 0x00098808 File Offset: 0x00096A08
		public unsafe long matchingRulesHash
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputedStyle.NativeFieldInfoPtr_matchingRulesHash);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputedStyle.NativeFieldInfoPtr_matchingRulesHash)) = value;
			}
		}

		// Token: 0x170009AB RID: 2475
		// (get) Token: 0x06002049 RID: 8265 RVA: 0x0009882C File Offset: 0x00096A2C
		// (set) Token: 0x0600204A RID: 8266 RVA: 0x00098854 File Offset: 0x00096A54
		public unsafe float dpiScaling
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputedStyle.NativeFieldInfoPtr_dpiScaling);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputedStyle.NativeFieldInfoPtr_dpiScaling)) = value;
			}
		}

		// Token: 0x170009AC RID: 2476
		// (get) Token: 0x0600204B RID: 8267 RVA: 0x00098878 File Offset: 0x00096A78
		// (set) Token: 0x0600204C RID: 8268 RVA: 0x000988AC File Offset: 0x00096AAC
		public unsafe Il2CppReferenceArray<ComputedTransitionProperty> computedTransitions
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputedStyle.NativeFieldInfoPtr_computedTransitions);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<ComputedTransitionProperty>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ComputedStyle.NativeFieldInfoPtr_computedTransitions), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0600204D RID: 8269 RVA: 0x000988D4 File Offset: 0x00096AD4
		public static ComputedStyle Create()
		{
			return UnityEngine.UIElements.StyleSheets.InitialStyle.Acquire();
		}

		// Token: 0x040015C8 RID: 5576
		private static readonly IntPtr NativeFieldInfoPtr_inheritedData;

		// Token: 0x040015C9 RID: 5577
		private static readonly IntPtr NativeFieldInfoPtr_layoutData;

		// Token: 0x040015CA RID: 5578
		private static readonly IntPtr NativeFieldInfoPtr_rareData;

		// Token: 0x040015CB RID: 5579
		private static readonly IntPtr NativeFieldInfoPtr_transformData;

		// Token: 0x040015CC RID: 5580
		private static readonly IntPtr NativeFieldInfoPtr_transitionData;

		// Token: 0x040015CD RID: 5581
		private static readonly IntPtr NativeFieldInfoPtr_visualData;

		// Token: 0x040015CE RID: 5582
		private static readonly IntPtr NativeFieldInfoPtr_yogaNode;

		// Token: 0x040015CF RID: 5583
		private static readonly IntPtr NativeFieldInfoPtr_customProperties;

		// Token: 0x040015D0 RID: 5584
		private static readonly IntPtr NativeFieldInfoPtr_matchingRulesHash;

		// Token: 0x040015D1 RID: 5585
		private static readonly IntPtr NativeFieldInfoPtr_dpiScaling;

		// Token: 0x040015D2 RID: 5586
		private static readonly IntPtr NativeFieldInfoPtr_computedTransitions;

		// Token: 0x040015D3 RID: 5587
		private static readonly IntPtr NativeMethodInfoPtr_get_customPropertiesCount_Public_get_Int32_0;

		// Token: 0x040015D4 RID: 5588
		private static readonly IntPtr NativeMethodInfoPtr_get_hasTransition_Public_get_Boolean_0;

		// Token: 0x040015D5 RID: 5589
		private static readonly IntPtr NativeMethodInfoPtr_FinalizeApply_Public_Void_byref_ComputedStyle_0;

		// Token: 0x040015D6 RID: 5590
		private static readonly IntPtr NativeMethodInfoPtr_SyncWithLayout_Public_Void_YogaNode_0;

		// Token: 0x040015D7 RID: 5591
		private static readonly IntPtr NativeMethodInfoPtr_ApplyGlobalKeyword_Private_Boolean_StylePropertyReader_byref_ComputedStyle_0;

		// Token: 0x040015D8 RID: 5592
		private static readonly IntPtr NativeMethodInfoPtr_ApplyGlobalKeyword_Private_Boolean_StylePropertyId_StyleKeyword_byref_ComputedStyle_0;

		// Token: 0x040015D9 RID: 5593
		private static readonly IntPtr NativeMethodInfoPtr_RemoveCustomStyleProperty_Private_Void_StylePropertyReader_0;

		// Token: 0x040015DA RID: 5594
		private static readonly IntPtr NativeMethodInfoPtr_ApplyCustomStyleProperty_Private_Void_StylePropertyReader_0;

		// Token: 0x040015DB RID: 5595
		private static readonly IntPtr NativeMethodInfoPtr_ApplyAllPropertyInitial_Private_Void_0;

		// Token: 0x040015DC RID: 5596
		private static readonly IntPtr NativeMethodInfoPtr_ResetComputedTransitions_Private_Void_0;

		// Token: 0x040015DD RID: 5597
		private static readonly IntPtr NativeMethodInfoPtr_CompareChanges_Public_Static_VersionChangeType_byref_ComputedStyle_byref_ComputedStyle_0;

		// Token: 0x040015DE RID: 5598
		private static readonly IntPtr NativeMethodInfoPtr_StartAnimationInlineTranslate_Public_Static_Boolean_VisualElement_byref_ComputedStyle_StyleTranslate_Int32_Int32_Func_2_Single_Single_0;

		// Token: 0x040015DF RID: 5599
		private static readonly IntPtr NativeMethodInfoPtr_get_alignContent_Public_get_Align_0;

		// Token: 0x040015E0 RID: 5600
		private static readonly IntPtr NativeMethodInfoPtr_get_alignItems_Public_get_Align_0;

		// Token: 0x040015E1 RID: 5601
		private static readonly IntPtr NativeMethodInfoPtr_get_alignSelf_Public_get_Align_0;

		// Token: 0x040015E2 RID: 5602
		private static readonly IntPtr NativeMethodInfoPtr_get_backgroundColor_Public_get_Color_0;

		// Token: 0x040015E3 RID: 5603
		private static readonly IntPtr NativeMethodInfoPtr_get_backgroundImage_Public_get_Background_0;

		// Token: 0x040015E4 RID: 5604
		private static readonly IntPtr NativeMethodInfoPtr_get_borderBottomColor_Public_get_Color_0;

		// Token: 0x040015E5 RID: 5605
		private static readonly IntPtr NativeMethodInfoPtr_get_borderBottomLeftRadius_Public_get_Length_0;

		// Token: 0x040015E6 RID: 5606
		private static readonly IntPtr NativeMethodInfoPtr_get_borderBottomRightRadius_Public_get_Length_0;

		// Token: 0x040015E7 RID: 5607
		private static readonly IntPtr NativeMethodInfoPtr_get_borderBottomWidth_Public_get_Single_0;

		// Token: 0x040015E8 RID: 5608
		private static readonly IntPtr NativeMethodInfoPtr_get_borderLeftColor_Public_get_Color_0;

		// Token: 0x040015E9 RID: 5609
		private static readonly IntPtr NativeMethodInfoPtr_get_borderLeftWidth_Public_get_Single_0;

		// Token: 0x040015EA RID: 5610
		private static readonly IntPtr NativeMethodInfoPtr_get_borderRightColor_Public_get_Color_0;

		// Token: 0x040015EB RID: 5611
		private static readonly IntPtr NativeMethodInfoPtr_get_borderRightWidth_Public_get_Single_0;

		// Token: 0x040015EC RID: 5612
		private static readonly IntPtr NativeMethodInfoPtr_get_borderTopColor_Public_get_Color_0;

		// Token: 0x040015ED RID: 5613
		private static readonly IntPtr NativeMethodInfoPtr_get_borderTopLeftRadius_Public_get_Length_0;

		// Token: 0x040015EE RID: 5614
		private static readonly IntPtr NativeMethodInfoPtr_get_borderTopRightRadius_Public_get_Length_0;

		// Token: 0x040015EF RID: 5615
		private static readonly IntPtr NativeMethodInfoPtr_get_borderTopWidth_Public_get_Single_0;

		// Token: 0x040015F0 RID: 5616
		private static readonly IntPtr NativeMethodInfoPtr_get_bottom_Public_get_Length_0;

		// Token: 0x040015F1 RID: 5617
		private static readonly IntPtr NativeMethodInfoPtr_get_color_Public_get_Color_0;

		// Token: 0x040015F2 RID: 5618
		private static readonly IntPtr NativeMethodInfoPtr_get_cursor_Public_get_Cursor_0;

		// Token: 0x040015F3 RID: 5619
		private static readonly IntPtr NativeMethodInfoPtr_get_display_Public_get_DisplayStyle_0;

		// Token: 0x040015F4 RID: 5620
		private static readonly IntPtr NativeMethodInfoPtr_get_flexBasis_Public_get_Length_0;

		// Token: 0x040015F5 RID: 5621
		private static readonly IntPtr NativeMethodInfoPtr_get_flexDirection_Public_get_FlexDirection_0;

		// Token: 0x040015F6 RID: 5622
		private static readonly IntPtr NativeMethodInfoPtr_get_flexGrow_Public_get_Single_0;

		// Token: 0x040015F7 RID: 5623
		private static readonly IntPtr NativeMethodInfoPtr_get_flexShrink_Public_get_Single_0;

		// Token: 0x040015F8 RID: 5624
		private static readonly IntPtr NativeMethodInfoPtr_get_flexWrap_Public_get_Wrap_0;

		// Token: 0x040015F9 RID: 5625
		private static readonly IntPtr NativeMethodInfoPtr_get_fontSize_Public_get_Length_0;

		// Token: 0x040015FA RID: 5626
		private static readonly IntPtr NativeMethodInfoPtr_get_height_Public_get_Length_0;

		// Token: 0x040015FB RID: 5627
		private static readonly IntPtr NativeMethodInfoPtr_get_justifyContent_Public_get_Justify_0;

		// Token: 0x040015FC RID: 5628
		private static readonly IntPtr NativeMethodInfoPtr_get_left_Public_get_Length_0;

		// Token: 0x040015FD RID: 5629
		private static readonly IntPtr NativeMethodInfoPtr_get_letterSpacing_Public_get_Length_0;

		// Token: 0x040015FE RID: 5630
		private static readonly IntPtr NativeMethodInfoPtr_get_marginBottom_Public_get_Length_0;

		// Token: 0x040015FF RID: 5631
		private static readonly IntPtr NativeMethodInfoPtr_get_marginLeft_Public_get_Length_0;

		// Token: 0x04001600 RID: 5632
		private static readonly IntPtr NativeMethodInfoPtr_get_marginRight_Public_get_Length_0;

		// Token: 0x04001601 RID: 5633
		private static readonly IntPtr NativeMethodInfoPtr_get_marginTop_Public_get_Length_0;

		// Token: 0x04001602 RID: 5634
		private static readonly IntPtr NativeMethodInfoPtr_get_maxHeight_Public_get_Length_0;

		// Token: 0x04001603 RID: 5635
		private static readonly IntPtr NativeMethodInfoPtr_get_maxWidth_Public_get_Length_0;

		// Token: 0x04001604 RID: 5636
		private static readonly IntPtr NativeMethodInfoPtr_get_minHeight_Public_get_Length_0;

		// Token: 0x04001605 RID: 5637
		private static readonly IntPtr NativeMethodInfoPtr_get_minWidth_Public_get_Length_0;

		// Token: 0x04001606 RID: 5638
		private static readonly IntPtr NativeMethodInfoPtr_get_opacity_Public_get_Single_0;

		// Token: 0x04001607 RID: 5639
		private static readonly IntPtr NativeMethodInfoPtr_get_overflow_Public_get_OverflowInternal_0;

		// Token: 0x04001608 RID: 5640
		private static readonly IntPtr NativeMethodInfoPtr_get_paddingBottom_Public_get_Length_0;

		// Token: 0x04001609 RID: 5641
		private static readonly IntPtr NativeMethodInfoPtr_get_paddingLeft_Public_get_Length_0;

		// Token: 0x0400160A RID: 5642
		private static readonly IntPtr NativeMethodInfoPtr_get_paddingRight_Public_get_Length_0;

		// Token: 0x0400160B RID: 5643
		private static readonly IntPtr NativeMethodInfoPtr_get_paddingTop_Public_get_Length_0;

		// Token: 0x0400160C RID: 5644
		private static readonly IntPtr NativeMethodInfoPtr_get_position_Public_get_Position_0;

		// Token: 0x0400160D RID: 5645
		private static readonly IntPtr NativeMethodInfoPtr_get_right_Public_get_Length_0;

		// Token: 0x0400160E RID: 5646
		private static readonly IntPtr NativeMethodInfoPtr_get_rotate_Public_get_Rotate_0;

		// Token: 0x0400160F RID: 5647
		private static readonly IntPtr NativeMethodInfoPtr_get_scale_Public_get_Scale_0;

		// Token: 0x04001610 RID: 5648
		private static readonly IntPtr NativeMethodInfoPtr_get_textOverflow_Public_get_TextOverflow_0;

		// Token: 0x04001611 RID: 5649
		private static readonly IntPtr NativeMethodInfoPtr_get_textShadow_Public_get_TextShadow_0;

		// Token: 0x04001612 RID: 5650
		private static readonly IntPtr NativeMethodInfoPtr_get_top_Public_get_Length_0;

		// Token: 0x04001613 RID: 5651
		private static readonly IntPtr NativeMethodInfoPtr_get_transformOrigin_Public_get_TransformOrigin_0;

		// Token: 0x04001614 RID: 5652
		private static readonly IntPtr NativeMethodInfoPtr_get_transitionDelay_Public_get_List_1_TimeValue_0;

		// Token: 0x04001615 RID: 5653
		private static readonly IntPtr NativeMethodInfoPtr_get_transitionDuration_Public_get_List_1_TimeValue_0;

		// Token: 0x04001616 RID: 5654
		private static readonly IntPtr NativeMethodInfoPtr_get_transitionProperty_Public_get_List_1_StylePropertyName_0;

		// Token: 0x04001617 RID: 5655
		private static readonly IntPtr NativeMethodInfoPtr_get_transitionTimingFunction_Public_get_List_1_EasingFunction_0;

		// Token: 0x04001618 RID: 5656
		private static readonly IntPtr NativeMethodInfoPtr_get_translate_Public_get_Translate_0;

		// Token: 0x04001619 RID: 5657
		private static readonly IntPtr NativeMethodInfoPtr_get_unityBackgroundImageTintColor_Public_get_Color_0;

		// Token: 0x0400161A RID: 5658
		private static readonly IntPtr NativeMethodInfoPtr_get_unityBackgroundScaleMode_Public_get_ScaleMode_0;

		// Token: 0x0400161B RID: 5659
		private static readonly IntPtr NativeMethodInfoPtr_get_unityFont_Public_get_Font_0;

		// Token: 0x0400161C RID: 5660
		private static readonly IntPtr NativeMethodInfoPtr_get_unityFontDefinition_Public_get_FontDefinition_0;

		// Token: 0x0400161D RID: 5661
		private static readonly IntPtr NativeMethodInfoPtr_get_unityFontStyleAndWeight_Public_get_FontStyle_0;

		// Token: 0x0400161E RID: 5662
		private static readonly IntPtr NativeMethodInfoPtr_get_unityOverflowClipBox_Public_get_OverflowClipBox_0;

		// Token: 0x0400161F RID: 5663
		private static readonly IntPtr NativeMethodInfoPtr_get_unityParagraphSpacing_Public_get_Length_0;

		// Token: 0x04001620 RID: 5664
		private static readonly IntPtr NativeMethodInfoPtr_get_unitySliceBottom_Public_get_Int32_0;

		// Token: 0x04001621 RID: 5665
		private static readonly IntPtr NativeMethodInfoPtr_get_unitySliceLeft_Public_get_Int32_0;

		// Token: 0x04001622 RID: 5666
		private static readonly IntPtr NativeMethodInfoPtr_get_unitySliceRight_Public_get_Int32_0;

		// Token: 0x04001623 RID: 5667
		private static readonly IntPtr NativeMethodInfoPtr_get_unitySliceTop_Public_get_Int32_0;

		// Token: 0x04001624 RID: 5668
		private static readonly IntPtr NativeMethodInfoPtr_get_unityTextAlign_Public_get_TextAnchor_0;

		// Token: 0x04001625 RID: 5669
		private static readonly IntPtr NativeMethodInfoPtr_get_unityTextOutlineColor_Public_get_Color_0;

		// Token: 0x04001626 RID: 5670
		private static readonly IntPtr NativeMethodInfoPtr_get_unityTextOutlineWidth_Public_get_Single_0;

		// Token: 0x04001627 RID: 5671
		private static readonly IntPtr NativeMethodInfoPtr_get_unityTextOverflowPosition_Public_get_TextOverflowPosition_0;

		// Token: 0x04001628 RID: 5672
		private static readonly IntPtr NativeMethodInfoPtr_get_visibility_Public_get_Visibility_0;

		// Token: 0x04001629 RID: 5673
		private static readonly IntPtr NativeMethodInfoPtr_get_whiteSpace_Public_get_WhiteSpace_0;

		// Token: 0x0400162A RID: 5674
		private static readonly IntPtr NativeMethodInfoPtr_get_width_Public_get_Length_0;

		// Token: 0x0400162B RID: 5675
		private static readonly IntPtr NativeMethodInfoPtr_get_wordSpacing_Public_get_Length_0;

		// Token: 0x0400162C RID: 5676
		private static readonly IntPtr NativeMethodInfoPtr_Create_Public_Static_ComputedStyle_byref_ComputedStyle_0;

		// Token: 0x0400162D RID: 5677
		private static readonly IntPtr NativeMethodInfoPtr_CreateInitial_Public_Static_ComputedStyle_0;

		// Token: 0x0400162E RID: 5678
		private static readonly IntPtr NativeMethodInfoPtr_Acquire_Public_ComputedStyle_0;

		// Token: 0x0400162F RID: 5679
		private static readonly IntPtr NativeMethodInfoPtr_Release_Public_Void_0;

		// Token: 0x04001630 RID: 5680
		private static readonly IntPtr NativeMethodInfoPtr_CopyFrom_Public_Void_byref_ComputedStyle_0;

		// Token: 0x04001631 RID: 5681
		private static readonly IntPtr NativeMethodInfoPtr_ApplyProperties_Public_Void_StylePropertyReader_byref_ComputedStyle_0;

		// Token: 0x04001632 RID: 5682
		private static readonly IntPtr NativeMethodInfoPtr_ApplyStyleValue_Public_Void_StyleValue_byref_ComputedStyle_0;

		// Token: 0x04001633 RID: 5683
		private static readonly IntPtr NativeMethodInfoPtr_ApplyStyleValueManaged_Public_Void_StyleValueManaged_byref_ComputedStyle_0;

		// Token: 0x04001634 RID: 5684
		private static readonly IntPtr NativeMethodInfoPtr_ApplyStyleCursor_Public_Void_Cursor_0;

		// Token: 0x04001635 RID: 5685
		private static readonly IntPtr NativeMethodInfoPtr_ApplyStyleTextShadow_Public_Void_TextShadow_0;

		// Token: 0x04001636 RID: 5686
		private static readonly IntPtr NativeMethodInfoPtr_ApplyFromComputedStyle_Public_Void_StylePropertyId_byref_ComputedStyle_0;

		// Token: 0x04001637 RID: 5687
		private static readonly IntPtr NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_Length_0;

		// Token: 0x04001638 RID: 5688
		private static readonly IntPtr NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_Single_0;

		// Token: 0x04001639 RID: 5689
		private static readonly IntPtr NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_Int32_0;

		// Token: 0x0400163A RID: 5690
		private static readonly IntPtr NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_Color_0;

		// Token: 0x0400163B RID: 5691
		private static readonly IntPtr NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_Background_0;

		// Token: 0x0400163C RID: 5692
		private static readonly IntPtr NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_Font_0;

		// Token: 0x0400163D RID: 5693
		private static readonly IntPtr NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_FontDefinition_0;

		// Token: 0x0400163E RID: 5694
		private static readonly IntPtr NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_TextShadow_0;

		// Token: 0x0400163F RID: 5695
		private static readonly IntPtr NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_Translate_0;

		// Token: 0x04001640 RID: 5696
		private static readonly IntPtr NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_TransformOrigin_0;

		// Token: 0x04001641 RID: 5697
		private static readonly IntPtr NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_Rotate_0;

		// Token: 0x04001642 RID: 5698
		private static readonly IntPtr NativeMethodInfoPtr_ApplyPropertyAnimation_Public_Void_VisualElement_StylePropertyId_Scale_0;

		// Token: 0x04001643 RID: 5699
		private static readonly IntPtr NativeMethodInfoPtr_StartAnimation_Public_Static_Boolean_VisualElement_StylePropertyId_byref_ComputedStyle_byref_ComputedStyle_Int32_Int32_Func_2_Single_Single_0;

		// Token: 0x04001644 RID: 5700
		private static readonly IntPtr NativeMethodInfoPtr_StartAnimationAllProperty_Public_Static_Boolean_VisualElement_byref_ComputedStyle_byref_ComputedStyle_Int32_Int32_Func_2_Single_Single_0;

		// Token: 0x04001645 RID: 5701
		private static readonly IntPtr NativeMethodInfoPtr_StartAnimationInline_Public_Static_Boolean_VisualElement_StylePropertyId_byref_ComputedStyle_StyleValue_Int32_Int32_Func_2_Single_Single_0;

		// Token: 0x04001646 RID: 5702
		private static readonly IntPtr NativeMethodInfoPtr_ApplyStyleTransformOrigin_Public_Void_TransformOrigin_0;

		// Token: 0x04001647 RID: 5703
		private static readonly IntPtr NativeMethodInfoPtr_ApplyStyleTranslate_Public_Void_Translate_0;

		// Token: 0x04001648 RID: 5704
		private static readonly IntPtr NativeMethodInfoPtr_ApplyStyleRotate_Public_Void_Rotate_0;

		// Token: 0x04001649 RID: 5705
		private static readonly IntPtr NativeMethodInfoPtr_ApplyStyleScale_Public_Void_Scale_0;

		// Token: 0x0400164A RID: 5706
		private static readonly IntPtr NativeMethodInfoPtr_ApplyInitialValue_Public_Void_StylePropertyReader_0;

		// Token: 0x0400164B RID: 5707
		private static readonly IntPtr NativeMethodInfoPtr_ApplyInitialValue_Public_Void_StylePropertyId_0;

		// Token: 0x0400164C RID: 5708
		private static readonly IntPtr NativeMethodInfoPtr_ApplyUnsetValue_Public_Void_StylePropertyReader_byref_ComputedStyle_0;

		// Token: 0x0400164D RID: 5709
		private static readonly IntPtr NativeMethodInfoPtr_ApplyUnsetValue_Public_Void_StylePropertyId_byref_ComputedStyle_0;
	}
}
