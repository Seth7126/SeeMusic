using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UI
{
	// Token: 0x02000052 RID: 82
	public static class LayoutUtility : Object
	{
		// Token: 0x060005A9 RID: 1449 RVA: 0x0001DBD8 File Offset: 0x0001BDD8
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 998466, RefRangeEnd = 998473, XrefRangeStart = 998450, XrefRangeEnd = 998466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetMinSize(RectTransform rect, int axis)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rect);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref axis;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutUtility.NativeMethodInfoPtr_GetMinSize_Public_Static_Single_RectTransform_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x0001DC44 File Offset: 0x0001BE44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 998473, XrefRangeEnd = 998475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetPreferredSize(RectTransform rect, int axis)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rect);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref axis;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutUtility.NativeMethodInfoPtr_GetPreferredSize_Public_Static_Single_RectTransform_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x0001DCB0 File Offset: 0x0001BEB0
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 998491, RefRangeEnd = 998495, XrefRangeStart = 998475, XrefRangeEnd = 998491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetFlexibleSize(RectTransform rect, int axis)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rect);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref axis;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutUtility.NativeMethodInfoPtr_GetFlexibleSize_Public_Static_Single_RectTransform_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x0001DD1C File Offset: 0x0001BF1C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 998495, XrefRangeEnd = 998511, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetMinWidth(RectTransform rect)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rect);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutUtility.NativeMethodInfoPtr_GetMinWidth_Public_Static_Single_RectTransform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x0001DD74 File Offset: 0x0001BF74
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 998541, RefRangeEnd = 998548, XrefRangeStart = 998511, XrefRangeEnd = 998541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetPreferredWidth(RectTransform rect)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rect);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutUtility.NativeMethodInfoPtr_GetPreferredWidth_Public_Static_Single_RectTransform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x0001DDCC File Offset: 0x0001BFCC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 998548, XrefRangeEnd = 998564, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetFlexibleWidth(RectTransform rect)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rect);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutUtility.NativeMethodInfoPtr_GetFlexibleWidth_Public_Static_Single_RectTransform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x0001DE24 File Offset: 0x0001C024
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 998564, XrefRangeEnd = 998580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetMinHeight(RectTransform rect)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rect);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutUtility.NativeMethodInfoPtr_GetMinHeight_Public_Static_Single_RectTransform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x0001DE7C File Offset: 0x0001C07C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 998610, RefRangeEnd = 998617, XrefRangeStart = 998580, XrefRangeEnd = 998610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetPreferredHeight(RectTransform rect)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rect);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutUtility.NativeMethodInfoPtr_GetPreferredHeight_Public_Static_Single_RectTransform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x0001DED4 File Offset: 0x0001C0D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 998617, XrefRangeEnd = 998633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetFlexibleHeight(RectTransform rect)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rect);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutUtility.NativeMethodInfoPtr_GetFlexibleHeight_Public_Static_Single_RectTransform_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0001DF2C File Offset: 0x0001C12C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 998633, XrefRangeEnd = 998634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetLayoutProperty(RectTransform rect, Func<ILayoutElement, float> property, float defaultValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rect);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(property);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutUtility.NativeMethodInfoPtr_GetLayoutProperty_Public_Static_Single_RectTransform_Func_2_ILayoutElement_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0001DFB0 File Offset: 0x0001C1B0
		[CallerCount(11)]
		[CachedScanResults(RefRangeStart = 998671, RefRangeEnd = 998682, XrefRangeStart = 998634, XrefRangeEnd = 998671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetLayoutProperty(RectTransform rect, Func<ILayoutElement, float> property, float defaultValue, out ILayoutElement source)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rect);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(property);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(LayoutUtility.NativeMethodInfoPtr_GetLayoutProperty_Public_Static_Single_RectTransform_Func_2_ILayoutElement_Single_Single_byref_ILayoutElement_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			source = ((intPtr4 == 0) ? null : new ILayoutElement(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0001E064 File Offset: 0x0001C264
		// Note: this type is marked as 'beforefieldinit'.
		static LayoutUtility()
		{
			Il2CppClassPointerStore<LayoutUtility>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.UI", "LayoutUtility");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LayoutUtility>.NativeClassPtr);
			LayoutUtility.NativeMethodInfoPtr_GetMinSize_Public_Static_Single_RectTransform_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutUtility>.NativeClassPtr, 100664086);
			LayoutUtility.NativeMethodInfoPtr_GetPreferredSize_Public_Static_Single_RectTransform_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutUtility>.NativeClassPtr, 100664087);
			LayoutUtility.NativeMethodInfoPtr_GetFlexibleSize_Public_Static_Single_RectTransform_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutUtility>.NativeClassPtr, 100664088);
			LayoutUtility.NativeMethodInfoPtr_GetMinWidth_Public_Static_Single_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutUtility>.NativeClassPtr, 100664089);
			LayoutUtility.NativeMethodInfoPtr_GetPreferredWidth_Public_Static_Single_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutUtility>.NativeClassPtr, 100664090);
			LayoutUtility.NativeMethodInfoPtr_GetFlexibleWidth_Public_Static_Single_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutUtility>.NativeClassPtr, 100664091);
			LayoutUtility.NativeMethodInfoPtr_GetMinHeight_Public_Static_Single_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutUtility>.NativeClassPtr, 100664092);
			LayoutUtility.NativeMethodInfoPtr_GetPreferredHeight_Public_Static_Single_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutUtility>.NativeClassPtr, 100664093);
			LayoutUtility.NativeMethodInfoPtr_GetFlexibleHeight_Public_Static_Single_RectTransform_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutUtility>.NativeClassPtr, 100664094);
			LayoutUtility.NativeMethodInfoPtr_GetLayoutProperty_Public_Static_Single_RectTransform_Func_2_ILayoutElement_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutUtility>.NativeClassPtr, 100664095);
			LayoutUtility.NativeMethodInfoPtr_GetLayoutProperty_Public_Static_Single_RectTransform_Func_2_ILayoutElement_Single_Single_byref_ILayoutElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutUtility>.NativeClassPtr, 100664096);
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x000025B8 File Offset: 0x000007B8
		public LayoutUtility(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000498 RID: 1176
		private static readonly IntPtr NativeMethodInfoPtr_GetMinSize_Public_Static_Single_RectTransform_Int32_0;

		// Token: 0x04000499 RID: 1177
		private static readonly IntPtr NativeMethodInfoPtr_GetPreferredSize_Public_Static_Single_RectTransform_Int32_0;

		// Token: 0x0400049A RID: 1178
		private static readonly IntPtr NativeMethodInfoPtr_GetFlexibleSize_Public_Static_Single_RectTransform_Int32_0;

		// Token: 0x0400049B RID: 1179
		private static readonly IntPtr NativeMethodInfoPtr_GetMinWidth_Public_Static_Single_RectTransform_0;

		// Token: 0x0400049C RID: 1180
		private static readonly IntPtr NativeMethodInfoPtr_GetPreferredWidth_Public_Static_Single_RectTransform_0;

		// Token: 0x0400049D RID: 1181
		private static readonly IntPtr NativeMethodInfoPtr_GetFlexibleWidth_Public_Static_Single_RectTransform_0;

		// Token: 0x0400049E RID: 1182
		private static readonly IntPtr NativeMethodInfoPtr_GetMinHeight_Public_Static_Single_RectTransform_0;

		// Token: 0x0400049F RID: 1183
		private static readonly IntPtr NativeMethodInfoPtr_GetPreferredHeight_Public_Static_Single_RectTransform_0;

		// Token: 0x040004A0 RID: 1184
		private static readonly IntPtr NativeMethodInfoPtr_GetFlexibleHeight_Public_Static_Single_RectTransform_0;

		// Token: 0x040004A1 RID: 1185
		private static readonly IntPtr NativeMethodInfoPtr_GetLayoutProperty_Public_Static_Single_RectTransform_Func_2_ILayoutElement_Single_Single_0;

		// Token: 0x040004A2 RID: 1186
		private static readonly IntPtr NativeMethodInfoPtr_GetLayoutProperty_Public_Static_Single_RectTransform_Func_2_ILayoutElement_Single_Single_byref_ILayoutElement_0;

		// Token: 0x02000053 RID: 83
		[ObfuscatedName("UnityEngine.UI.LayoutUtility/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique : Object
		{
			// Token: 0x060005B6 RID: 1462 RVA: 0x0001E170 File Offset: 0x0001C370
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005B7 RID: 1463 RVA: 0x0001E1BC File Offset: 0x0001C3BC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 998418, XrefRangeEnd = 998422, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _GetMinWidth_b__3_0(ILayoutElement e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeMethodInfoPtr__GetMinWidth_b__3_0_Internal_Single_ILayoutElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060005B8 RID: 1464 RVA: 0x0001E224 File Offset: 0x0001C424
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 998422, XrefRangeEnd = 998426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _GetPreferredWidth_b__4_0(ILayoutElement e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeMethodInfoPtr__GetPreferredWidth_b__4_0_Internal_Single_ILayoutElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060005B9 RID: 1465 RVA: 0x0001E28C File Offset: 0x0001C48C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 998426, XrefRangeEnd = 998430, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _GetPreferredWidth_b__4_1(ILayoutElement e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeMethodInfoPtr__GetPreferredWidth_b__4_1_Internal_Single_ILayoutElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060005BA RID: 1466 RVA: 0x0001E2F4 File Offset: 0x0001C4F4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 998430, XrefRangeEnd = 998434, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _GetFlexibleWidth_b__5_0(ILayoutElement e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeMethodInfoPtr__GetFlexibleWidth_b__5_0_Internal_Single_ILayoutElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060005BB RID: 1467 RVA: 0x0001E35C File Offset: 0x0001C55C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 998434, XrefRangeEnd = 998438, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _GetMinHeight_b__6_0(ILayoutElement e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeMethodInfoPtr__GetMinHeight_b__6_0_Internal_Single_ILayoutElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060005BC RID: 1468 RVA: 0x0001E3C4 File Offset: 0x0001C5C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 998438, XrefRangeEnd = 998442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _GetPreferredHeight_b__7_0(ILayoutElement e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeMethodInfoPtr__GetPreferredHeight_b__7_0_Internal_Single_ILayoutElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060005BD RID: 1469 RVA: 0x0001E42C File Offset: 0x0001C62C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 998442, XrefRangeEnd = 998446, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _GetPreferredHeight_b__7_1(ILayoutElement e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeMethodInfoPtr__GetPreferredHeight_b__7_1_Internal_Single_ILayoutElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060005BE RID: 1470 RVA: 0x0001E494 File Offset: 0x0001C694
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 998446, XrefRangeEnd = 998450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe float _GetFlexibleHeight_b__8_0(ILayoutElement e)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeMethodInfoPtr__GetFlexibleHeight_b__8_0_Internal_Single_ILayoutElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060005BF RID: 1471 RVA: 0x0001E4FC File Offset: 0x0001C6FC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique()
			{
				Il2CppClassPointerStore<LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<LayoutUtility>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique>.NativeClassPtr);
				LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique>.NativeClassPtr, "<>9");
				LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeFieldInfoPtr___9__3_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique>.NativeClassPtr, "<>9__3_0");
				LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeFieldInfoPtr___9__4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique>.NativeClassPtr, "<>9__4_0");
				LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeFieldInfoPtr___9__4_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique>.NativeClassPtr, "<>9__4_1");
				LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeFieldInfoPtr___9__5_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique>.NativeClassPtr, "<>9__5_0");
				LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeFieldInfoPtr___9__6_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique>.NativeClassPtr, "<>9__6_0");
				LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeFieldInfoPtr___9__7_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique>.NativeClassPtr, "<>9__7_0");
				LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeFieldInfoPtr___9__7_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique>.NativeClassPtr, "<>9__7_1");
				LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeFieldInfoPtr___9__8_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique>.NativeClassPtr, "<>9__8_0");
				LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique>.NativeClassPtr, 100664098);
				LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeMethodInfoPtr__GetMinWidth_b__3_0_Internal_Single_ILayoutElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique>.NativeClassPtr, 100664099);
				LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeMethodInfoPtr__GetPreferredWidth_b__4_0_Internal_Single_ILayoutElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique>.NativeClassPtr, 100664100);
				LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeMethodInfoPtr__GetPreferredWidth_b__4_1_Internal_Single_ILayoutElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique>.NativeClassPtr, 100664101);
				LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeMethodInfoPtr__GetFlexibleWidth_b__5_0_Internal_Single_ILayoutElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique>.NativeClassPtr, 100664102);
				LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeMethodInfoPtr__GetMinHeight_b__6_0_Internal_Single_ILayoutElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique>.NativeClassPtr, 100664103);
				LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeMethodInfoPtr__GetPreferredHeight_b__7_0_Internal_Single_ILayoutElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique>.NativeClassPtr, 100664104);
				LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeMethodInfoPtr__GetPreferredHeight_b__7_1_Internal_Single_ILayoutElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique>.NativeClassPtr, 100664105);
				LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeMethodInfoPtr__GetFlexibleHeight_b__8_0_Internal_Single_ILayoutElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique>.NativeClassPtr, 100664106);
			}

			// Token: 0x060005C0 RID: 1472 RVA: 0x000025B8 File Offset: 0x000007B8
			public ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170001E8 RID: 488
			// (get) Token: 0x060005C1 RID: 1473 RVA: 0x0001E690 File Offset: 0x0001C890
			// (set) Token: 0x060005C2 RID: 1474 RVA: 0x0001E6BB File Offset: 0x0001C8BB
			public unsafe static LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001E9 RID: 489
			// (get) Token: 0x060005C3 RID: 1475 RVA: 0x0001E6D0 File Offset: 0x0001C8D0
			// (set) Token: 0x060005C4 RID: 1476 RVA: 0x0001E6FB File Offset: 0x0001C8FB
			public unsafe static Func<ILayoutElement, float> __9__3_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeFieldInfoPtr___9__3_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ILayoutElement, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeFieldInfoPtr___9__3_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001EA RID: 490
			// (get) Token: 0x060005C5 RID: 1477 RVA: 0x0001E710 File Offset: 0x0001C910
			// (set) Token: 0x060005C6 RID: 1478 RVA: 0x0001E73B File Offset: 0x0001C93B
			public unsafe static Func<ILayoutElement, float> __9__4_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeFieldInfoPtr___9__4_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ILayoutElement, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeFieldInfoPtr___9__4_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001EB RID: 491
			// (get) Token: 0x060005C7 RID: 1479 RVA: 0x0001E750 File Offset: 0x0001C950
			// (set) Token: 0x060005C8 RID: 1480 RVA: 0x0001E77B File Offset: 0x0001C97B
			public unsafe static Func<ILayoutElement, float> __9__4_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeFieldInfoPtr___9__4_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ILayoutElement, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeFieldInfoPtr___9__4_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001EC RID: 492
			// (get) Token: 0x060005C9 RID: 1481 RVA: 0x0001E790 File Offset: 0x0001C990
			// (set) Token: 0x060005CA RID: 1482 RVA: 0x0001E7BB File Offset: 0x0001C9BB
			public unsafe static Func<ILayoutElement, float> __9__5_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeFieldInfoPtr___9__5_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ILayoutElement, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeFieldInfoPtr___9__5_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001ED RID: 493
			// (get) Token: 0x060005CB RID: 1483 RVA: 0x0001E7D0 File Offset: 0x0001C9D0
			// (set) Token: 0x060005CC RID: 1484 RVA: 0x0001E7FB File Offset: 0x0001C9FB
			public unsafe static Func<ILayoutElement, float> __9__6_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeFieldInfoPtr___9__6_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ILayoutElement, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeFieldInfoPtr___9__6_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001EE RID: 494
			// (get) Token: 0x060005CD RID: 1485 RVA: 0x0001E810 File Offset: 0x0001CA10
			// (set) Token: 0x060005CE RID: 1486 RVA: 0x0001E83B File Offset: 0x0001CA3B
			public unsafe static Func<ILayoutElement, float> __9__7_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeFieldInfoPtr___9__7_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ILayoutElement, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeFieldInfoPtr___9__7_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001EF RID: 495
			// (get) Token: 0x060005CF RID: 1487 RVA: 0x0001E850 File Offset: 0x0001CA50
			// (set) Token: 0x060005D0 RID: 1488 RVA: 0x0001E87B File Offset: 0x0001CA7B
			public unsafe static Func<ILayoutElement, float> __9__7_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeFieldInfoPtr___9__7_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ILayoutElement, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeFieldInfoPtr___9__7_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170001F0 RID: 496
			// (get) Token: 0x060005D1 RID: 1489 RVA: 0x0001E890 File Offset: 0x0001CA90
			// (set) Token: 0x060005D2 RID: 1490 RVA: 0x0001E8BB File Offset: 0x0001CABB
			public unsafe static Func<ILayoutElement, float> __9__8_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeFieldInfoPtr___9__8_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<ILayoutElement, float>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(LayoutUtility.ObjectCompilerGeneratedNPrivateSealedObFu2ILSiFu2ILSiFuUnique.NativeFieldInfoPtr___9__8_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040004A3 RID: 1187
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040004A4 RID: 1188
			private static readonly IntPtr NativeFieldInfoPtr___9__3_0;

			// Token: 0x040004A5 RID: 1189
			private static readonly IntPtr NativeFieldInfoPtr___9__4_0;

			// Token: 0x040004A6 RID: 1190
			private static readonly IntPtr NativeFieldInfoPtr___9__4_1;

			// Token: 0x040004A7 RID: 1191
			private static readonly IntPtr NativeFieldInfoPtr___9__5_0;

			// Token: 0x040004A8 RID: 1192
			private static readonly IntPtr NativeFieldInfoPtr___9__6_0;

			// Token: 0x040004A9 RID: 1193
			private static readonly IntPtr NativeFieldInfoPtr___9__7_0;

			// Token: 0x040004AA RID: 1194
			private static readonly IntPtr NativeFieldInfoPtr___9__7_1;

			// Token: 0x040004AB RID: 1195
			private static readonly IntPtr NativeFieldInfoPtr___9__8_0;

			// Token: 0x040004AC RID: 1196
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040004AD RID: 1197
			private static readonly IntPtr NativeMethodInfoPtr__GetMinWidth_b__3_0_Internal_Single_ILayoutElement_0;

			// Token: 0x040004AE RID: 1198
			private static readonly IntPtr NativeMethodInfoPtr__GetPreferredWidth_b__4_0_Internal_Single_ILayoutElement_0;

			// Token: 0x040004AF RID: 1199
			private static readonly IntPtr NativeMethodInfoPtr__GetPreferredWidth_b__4_1_Internal_Single_ILayoutElement_0;

			// Token: 0x040004B0 RID: 1200
			private static readonly IntPtr NativeMethodInfoPtr__GetFlexibleWidth_b__5_0_Internal_Single_ILayoutElement_0;

			// Token: 0x040004B1 RID: 1201
			private static readonly IntPtr NativeMethodInfoPtr__GetMinHeight_b__6_0_Internal_Single_ILayoutElement_0;

			// Token: 0x040004B2 RID: 1202
			private static readonly IntPtr NativeMethodInfoPtr__GetPreferredHeight_b__7_0_Internal_Single_ILayoutElement_0;

			// Token: 0x040004B3 RID: 1203
			private static readonly IntPtr NativeMethodInfoPtr__GetPreferredHeight_b__7_1_Internal_Single_ILayoutElement_0;

			// Token: 0x040004B4 RID: 1204
			private static readonly IntPtr NativeMethodInfoPtr__GetFlexibleHeight_b__8_0_Internal_Single_ILayoutElement_0;
		}
	}
}
