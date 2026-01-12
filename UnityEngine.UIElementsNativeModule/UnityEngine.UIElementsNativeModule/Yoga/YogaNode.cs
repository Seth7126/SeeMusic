using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.Yoga
{
	// Token: 0x02000036 RID: 54
	public class YogaNode : Object
	{
		// Token: 0x060000F4 RID: 244 RVA: 0x00004F04 File Offset: 0x00003104
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1161512, RefRangeEnd = 1161515, XrefRangeStart = 1161501, XrefRangeEnd = 1161512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe YogaNode(YogaConfig config = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<YogaNode>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(config);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr__ctor_Public_Void_YogaConfig_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00004F68 File Offset: 0x00003168
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161515, XrefRangeEnd = 1161523, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), YogaNode.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000184 RID: 388 RVA: 0x00007774 File Offset: 0x00005974
		// (set) Token: 0x060000F6 RID: 246 RVA: 0x00004FB8 File Offset: 0x000031B8
		public unsafe YogaConfig Config
		{
			get
			{
				return this._config;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1161531, RefRangeEnd = 1161533, XrefRangeStart = 1161523, XrefRangeEnd = 1161531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_Config_Internal_set_Void_YogaConfig_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00005014 File Offset: 0x00003214
		public unsafe bool IsDirty
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1161535, RefRangeEnd = 1161536, XrefRangeStart = 1161533, XrefRangeEnd = 1161535, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_get_IsDirty_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00005064 File Offset: 0x00003264
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161536, XrefRangeEnd = 1161538, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void MarkDirty()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), YogaNode.NativeMethodInfoPtr_MarkDirty_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x000050B4 File Offset: 0x000032B4
		public unsafe bool HasNewLayout
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1161540, RefRangeEnd = 1161541, XrefRangeStart = 1161538, XrefRangeEnd = 1161540, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_get_HasNewLayout_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000FA RID: 250 RVA: 0x00005104 File Offset: 0x00003304
		public unsafe bool IsMeasureDefined
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1161541, RefRangeEnd = 1161544, XrefRangeStart = 1161541, XrefRangeEnd = 1161541, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_get_IsMeasureDefined_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000FB RID: 251 RVA: 0x00005154 File Offset: 0x00003354
		public unsafe bool IsBaselineDefined
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_get_IsBaselineDefined_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000FC RID: 252 RVA: 0x000051A4 File Offset: 0x000033A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1161547, RefRangeEnd = 1161549, XrefRangeStart = 1161544, XrefRangeEnd = 1161547, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyStyle(YogaNode srcNode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(srcNode);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_CopyStyle_Public_Void_YogaNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000189 RID: 393 RVA: 0x000077FC File Offset: 0x000059FC
		// (set) Token: 0x060000FD RID: 253 RVA: 0x00005200 File Offset: 0x00003400
		public unsafe YogaFlexDirection FlexDirection
		{
			get
			{
				return Native.YGNodeStyleGetFlexDirection(this._ygNode);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1161551, RefRangeEnd = 1161554, XrefRangeStart = 1161549, XrefRangeEnd = 1161551, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_FlexDirection_Public_set_Void_YogaFlexDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600018A RID: 394 RVA: 0x0000781C File Offset: 0x00005A1C
		// (set) Token: 0x060000FE RID: 254 RVA: 0x00005254 File Offset: 0x00003454
		public unsafe YogaJustify JustifyContent
		{
			get
			{
				return Native.YGNodeStyleGetJustifyContent(this._ygNode);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1161556, RefRangeEnd = 1161558, XrefRangeStart = 1161554, XrefRangeEnd = 1161556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_JustifyContent_Public_set_Void_YogaJustify_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600018B RID: 395 RVA: 0x0000783C File Offset: 0x00005A3C
		// (set) Token: 0x060000FF RID: 255 RVA: 0x000052A8 File Offset: 0x000034A8
		public unsafe YogaDisplay Display
		{
			get
			{
				return Native.YGNodeStyleGetDisplay(this._ygNode);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1161560, RefRangeEnd = 1161563, XrefRangeStart = 1161558, XrefRangeEnd = 1161560, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_Display_Public_set_Void_YogaDisplay_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600018C RID: 396 RVA: 0x0000785C File Offset: 0x00005A5C
		// (set) Token: 0x06000100 RID: 256 RVA: 0x000052FC File Offset: 0x000034FC
		public unsafe YogaAlign AlignItems
		{
			get
			{
				return Native.YGNodeStyleGetAlignItems(this._ygNode);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1161565, RefRangeEnd = 1161567, XrefRangeStart = 1161563, XrefRangeEnd = 1161565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_AlignItems_Public_set_Void_YogaAlign_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600018D RID: 397 RVA: 0x0000787C File Offset: 0x00005A7C
		// (set) Token: 0x06000101 RID: 257 RVA: 0x00005350 File Offset: 0x00003550
		public unsafe YogaAlign AlignSelf
		{
			get
			{
				return Native.YGNodeStyleGetAlignSelf(this._ygNode);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1161569, RefRangeEnd = 1161571, XrefRangeStart = 1161567, XrefRangeEnd = 1161569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_AlignSelf_Public_set_Void_YogaAlign_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600018E RID: 398 RVA: 0x0000789C File Offset: 0x00005A9C
		// (set) Token: 0x06000102 RID: 258 RVA: 0x000053A4 File Offset: 0x000035A4
		public unsafe YogaAlign AlignContent
		{
			get
			{
				return Native.YGNodeStyleGetAlignContent(this._ygNode);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1161573, RefRangeEnd = 1161575, XrefRangeStart = 1161571, XrefRangeEnd = 1161573, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_AlignContent_Public_set_Void_YogaAlign_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600018F RID: 399 RVA: 0x000078BC File Offset: 0x00005ABC
		// (set) Token: 0x06000103 RID: 259 RVA: 0x000053F8 File Offset: 0x000035F8
		public unsafe YogaPositionType PositionType
		{
			get
			{
				return Native.YGNodeStyleGetPositionType(this._ygNode);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1161577, RefRangeEnd = 1161580, XrefRangeStart = 1161575, XrefRangeEnd = 1161577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_PositionType_Public_set_Void_YogaPositionType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000190 RID: 400 RVA: 0x000078DC File Offset: 0x00005ADC
		// (set) Token: 0x06000104 RID: 260 RVA: 0x0000544C File Offset: 0x0000364C
		public unsafe YogaWrap Wrap
		{
			get
			{
				return Native.YGNodeStyleGetFlexWrap(this._ygNode);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1161582, RefRangeEnd = 1161584, XrefRangeStart = 1161580, XrefRangeEnd = 1161582, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_Wrap_Public_set_Void_YogaWrap_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001C RID: 28
		// (set) Token: 0x06000105 RID: 261 RVA: 0x000054A0 File Offset: 0x000036A0
		public unsafe float Flex
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1161586, RefRangeEnd = 1161587, XrefRangeStart = 1161584, XrefRangeEnd = 1161586, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_Flex_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000191 RID: 401 RVA: 0x000078FC File Offset: 0x00005AFC
		// (set) Token: 0x06000106 RID: 262 RVA: 0x000054F4 File Offset: 0x000036F4
		public unsafe float FlexGrow
		{
			get
			{
				return Native.YGNodeStyleGetFlexGrow(this._ygNode);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1161589, RefRangeEnd = 1161591, XrefRangeStart = 1161587, XrefRangeEnd = 1161589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_FlexGrow_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000192 RID: 402 RVA: 0x0000791C File Offset: 0x00005B1C
		// (set) Token: 0x06000107 RID: 263 RVA: 0x00005548 File Offset: 0x00003748
		public unsafe float FlexShrink
		{
			get
			{
				return Native.YGNodeStyleGetFlexShrink(this._ygNode);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1161593, RefRangeEnd = 1161595, XrefRangeStart = 1161591, XrefRangeEnd = 1161593, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_FlexShrink_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000193 RID: 403 RVA: 0x0000793C File Offset: 0x00005B3C
		// (set) Token: 0x06000108 RID: 264 RVA: 0x0000559C File Offset: 0x0000379C
		public unsafe YogaValue FlexBasis
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetFlexBasis(this._ygNode));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1161601, RefRangeEnd = 1161603, XrefRangeStart = 1161595, XrefRangeEnd = 1161601, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_FlexBasis_Public_set_Void_YogaValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000194 RID: 404 RVA: 0x00007960 File Offset: 0x00005B60
		// (set) Token: 0x06000109 RID: 265 RVA: 0x000055F0 File Offset: 0x000037F0
		public unsafe YogaValue Width
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetWidth(this._ygNode));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1161609, RefRangeEnd = 1161611, XrefRangeStart = 1161603, XrefRangeEnd = 1161609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_Width_Public_set_Void_YogaValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000195 RID: 405 RVA: 0x00007984 File Offset: 0x00005B84
		// (set) Token: 0x0600010A RID: 266 RVA: 0x00005644 File Offset: 0x00003844
		public unsafe YogaValue Height
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetHeight(this._ygNode));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1161617, RefRangeEnd = 1161619, XrefRangeStart = 1161611, XrefRangeEnd = 1161617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_Height_Public_set_Void_YogaValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000196 RID: 406 RVA: 0x000079A8 File Offset: 0x00005BA8
		// (set) Token: 0x0600010B RID: 267 RVA: 0x00005698 File Offset: 0x00003898
		public unsafe YogaValue MaxWidth
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetMaxWidth(this._ygNode));
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1161621, RefRangeEnd = 1161622, XrefRangeStart = 1161619, XrefRangeEnd = 1161621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_MaxWidth_Public_set_Void_YogaValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000197 RID: 407 RVA: 0x000079CC File Offset: 0x00005BCC
		// (set) Token: 0x0600010C RID: 268 RVA: 0x000056EC File Offset: 0x000038EC
		public unsafe YogaValue MaxHeight
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetMaxHeight(this._ygNode));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1161624, RefRangeEnd = 1161626, XrefRangeStart = 1161622, XrefRangeEnd = 1161624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_MaxHeight_Public_set_Void_YogaValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000198 RID: 408 RVA: 0x000079F0 File Offset: 0x00005BF0
		// (set) Token: 0x0600010D RID: 269 RVA: 0x00005740 File Offset: 0x00003940
		public unsafe YogaValue MinWidth
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetMinWidth(this._ygNode));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1161628, RefRangeEnd = 1161630, XrefRangeStart = 1161626, XrefRangeEnd = 1161628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_MinWidth_Public_set_Void_YogaValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000199 RID: 409 RVA: 0x00007A14 File Offset: 0x00005C14
		// (set) Token: 0x0600010E RID: 270 RVA: 0x00005794 File Offset: 0x00003994
		public unsafe YogaValue MinHeight
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetMinHeight(this._ygNode));
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1161632, RefRangeEnd = 1161633, XrefRangeStart = 1161630, XrefRangeEnd = 1161632, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_MinHeight_Public_set_Void_YogaValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x0600010F RID: 271 RVA: 0x000057E8 File Offset: 0x000039E8
		public unsafe float LayoutX
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1161635, RefRangeEnd = 1161639, XrefRangeStart = 1161633, XrefRangeEnd = 1161635, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_get_LayoutX_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000110 RID: 272 RVA: 0x00005838 File Offset: 0x00003A38
		public unsafe float LayoutY
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 1161641, RefRangeEnd = 1161645, XrefRangeStart = 1161639, XrefRangeEnd = 1161641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_get_LayoutY_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00005888 File Offset: 0x00003A88
		public unsafe float LayoutRight
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1161647, RefRangeEnd = 1161648, XrefRangeStart = 1161645, XrefRangeEnd = 1161647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_get_LayoutRight_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000112 RID: 274 RVA: 0x000058D8 File Offset: 0x00003AD8
		public unsafe float LayoutBottom
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1161650, RefRangeEnd = 1161651, XrefRangeStart = 1161648, XrefRangeEnd = 1161650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_get_LayoutBottom_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000113 RID: 275 RVA: 0x00005928 File Offset: 0x00003B28
		public unsafe float LayoutWidth
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1161653, RefRangeEnd = 1161658, XrefRangeStart = 1161651, XrefRangeEnd = 1161653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_get_LayoutWidth_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000114 RID: 276 RVA: 0x00005978 File Offset: 0x00003B78
		public unsafe float LayoutHeight
		{
			[CallerCount(5)]
			[CachedScanResults(RefRangeStart = 1161660, RefRangeEnd = 1161665, XrefRangeStart = 1161658, XrefRangeEnd = 1161660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_get_LayoutHeight_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600019D RID: 413 RVA: 0x00007A88 File Offset: 0x00005C88
		// (set) Token: 0x06000115 RID: 277 RVA: 0x000059C8 File Offset: 0x00003BC8
		public unsafe YogaOverflow Overflow
		{
			get
			{
				return Native.YGNodeStyleGetOverflow(this._ygNode);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1161667, RefRangeEnd = 1161669, XrefRangeStart = 1161665, XrefRangeEnd = 1161667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_Overflow_Public_set_Void_YogaOverflow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000116 RID: 278 RVA: 0x00005A1C File Offset: 0x00003C1C
		public unsafe int Count
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161669, XrefRangeEnd = 1161670, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_get_Count_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00005A6C File Offset: 0x00003C6C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1161672, RefRangeEnd = 1161673, XrefRangeStart = 1161670, XrefRangeEnd = 1161672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MarkLayoutSeen()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_MarkLayoutSeen_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00005AB0 File Offset: 0x00003CB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1161691, RefRangeEnd = 1161692, XrefRangeStart = 1161673, XrefRangeEnd = 1161691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Insert(int index, YogaNode node)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(node);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_Insert_Public_Void_Int32_YogaNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00005B1C File Offset: 0x00003D1C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1161702, RefRangeEnd = 1161703, XrefRangeStart = 1161692, XrefRangeEnd = 1161702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemoveAt(int index)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref index;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_RemoveAt_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00005B70 File Offset: 0x00003D70
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1161714, RefRangeEnd = 1161715, XrefRangeStart = 1161703, XrefRangeEnd = 1161714, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Clear()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_Clear_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00005BB4 File Offset: 0x00003DB4
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1161720, RefRangeEnd = 1161723, XrefRangeStart = 1161715, XrefRangeEnd = 1161720, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetMeasureFunction(MeasureFunction measureFunction)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(measureFunction);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_SetMeasureFunction_Public_Void_MeasureFunction_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00005C10 File Offset: 0x00003E10
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1161727, RefRangeEnd = 1161728, XrefRangeStart = 1161723, XrefRangeEnd = 1161727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CalculateLayout(float width = float.NaN, float height = float.NaN)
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_CalculateLayout_Public_Void_Single_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600011D RID: 285 RVA: 0x00005C78 File Offset: 0x00003E78
		[CallerCount(0)]
		public unsafe static YogaSize MeasureInternal(YogaNode node, float width, YogaMeasureMode widthMode, float height, YogaMeasureMode heightMode)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref widthMode;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref heightMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_MeasureInternal_Public_Static_YogaSize_YogaNode_Single_YogaMeasureMode_Single_YogaMeasureMode_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00005D1C File Offset: 0x00003F1C
		[CallerCount(0)]
		public unsafe static float BaselineInternal(YogaNode node, float width, float height)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(node);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_BaselineInternal_Public_Static_Single_YogaNode_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00005D9C File Offset: 0x00003F9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161728, XrefRangeEnd = 1161734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator<YogaNode> GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_YogaNode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator<YogaNode>>(intPtr3) : null;
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00005DF4 File Offset: 0x00003FF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161734, XrefRangeEnd = 1161740, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IEnumerator System_Collections_IEnumerable_GetEnumerator()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEnumerator>(intPtr3) : null;
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000150 RID: 336 RVA: 0x000071A4 File Offset: 0x000053A4
		// (set) Token: 0x06000121 RID: 289 RVA: 0x00005E4C File Offset: 0x0000404C
		public unsafe YogaValue Left
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetPosition(this._ygNode, YogaEdge.Left));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1161742, RefRangeEnd = 1161744, XrefRangeStart = 1161740, XrefRangeEnd = 1161742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_Left_Public_set_Void_YogaValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000151 RID: 337 RVA: 0x000071C8 File Offset: 0x000053C8
		// (set) Token: 0x06000122 RID: 290 RVA: 0x00005EA0 File Offset: 0x000040A0
		public unsafe YogaValue Top
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetPosition(this._ygNode, YogaEdge.Top));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1161749, RefRangeEnd = 1161751, XrefRangeStart = 1161744, XrefRangeEnd = 1161749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_Top_Public_set_Void_YogaValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000152 RID: 338 RVA: 0x000071EC File Offset: 0x000053EC
		// (set) Token: 0x06000123 RID: 291 RVA: 0x00005EF4 File Offset: 0x000040F4
		public unsafe YogaValue Right
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetPosition(this._ygNode, YogaEdge.Right));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1161756, RefRangeEnd = 1161758, XrefRangeStart = 1161751, XrefRangeEnd = 1161756, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_Right_Public_set_Void_YogaValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000153 RID: 339 RVA: 0x00007210 File Offset: 0x00005410
		// (set) Token: 0x06000124 RID: 292 RVA: 0x00005F48 File Offset: 0x00004148
		public unsafe YogaValue Bottom
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetPosition(this._ygNode, YogaEdge.Bottom));
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1161763, RefRangeEnd = 1161766, XrefRangeStart = 1161758, XrefRangeEnd = 1161763, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_Bottom_Public_set_Void_YogaValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00005F9C File Offset: 0x0000419C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161766, XrefRangeEnd = 1161771, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetStylePosition(YogaEdge edge, YogaValue value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref edge;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_SetStylePosition_Private_Void_YogaEdge_YogaValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000158 RID: 344 RVA: 0x00007294 File Offset: 0x00005494
		// (set) Token: 0x06000126 RID: 294 RVA: 0x00006004 File Offset: 0x00004204
		public unsafe YogaValue MarginLeft
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetMargin(this._ygNode, YogaEdge.Left));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1161772, RefRangeEnd = 1161774, XrefRangeStart = 1161771, XrefRangeEnd = 1161772, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_MarginLeft_Public_set_Void_YogaValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000159 RID: 345 RVA: 0x000072B8 File Offset: 0x000054B8
		// (set) Token: 0x06000127 RID: 295 RVA: 0x00006058 File Offset: 0x00004258
		public unsafe YogaValue MarginTop
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetMargin(this._ygNode, YogaEdge.Top));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1161775, RefRangeEnd = 1161777, XrefRangeStart = 1161774, XrefRangeEnd = 1161775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_MarginTop_Public_set_Void_YogaValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600015A RID: 346 RVA: 0x000072DC File Offset: 0x000054DC
		// (set) Token: 0x06000128 RID: 296 RVA: 0x000060AC File Offset: 0x000042AC
		public unsafe YogaValue MarginRight
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetMargin(this._ygNode, YogaEdge.Right));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1161778, RefRangeEnd = 1161780, XrefRangeStart = 1161777, XrefRangeEnd = 1161778, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_MarginRight_Public_set_Void_YogaValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600015B RID: 347 RVA: 0x00007300 File Offset: 0x00005500
		// (set) Token: 0x06000129 RID: 297 RVA: 0x00006100 File Offset: 0x00004300
		public unsafe YogaValue MarginBottom
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetMargin(this._ygNode, YogaEdge.Bottom));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1161781, RefRangeEnd = 1161783, XrefRangeStart = 1161780, XrefRangeEnd = 1161781, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_MarginBottom_Public_set_Void_YogaValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00006154 File Offset: 0x00004354
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 1161790, RefRangeEnd = 1161794, XrefRangeStart = 1161783, XrefRangeEnd = 1161790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetStyleMargin(YogaEdge edge, YogaValue value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref edge;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_SetStyleMargin_Private_Void_YogaEdge_YogaValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000166 RID: 358 RVA: 0x00007414 File Offset: 0x00005614
		// (set) Token: 0x0600012B RID: 299 RVA: 0x000061BC File Offset: 0x000043BC
		public unsafe YogaValue PaddingLeft
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetPadding(this._ygNode, YogaEdge.Left));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1161796, RefRangeEnd = 1161798, XrefRangeStart = 1161794, XrefRangeEnd = 1161796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_PaddingLeft_Public_set_Void_YogaValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000167 RID: 359 RVA: 0x00007438 File Offset: 0x00005638
		// (set) Token: 0x0600012C RID: 300 RVA: 0x00006210 File Offset: 0x00004410
		public unsafe YogaValue PaddingTop
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetPadding(this._ygNode, YogaEdge.Top));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1161803, RefRangeEnd = 1161805, XrefRangeStart = 1161798, XrefRangeEnd = 1161803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_PaddingTop_Public_set_Void_YogaValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000168 RID: 360 RVA: 0x0000745C File Offset: 0x0000565C
		// (set) Token: 0x0600012D RID: 301 RVA: 0x00006264 File Offset: 0x00004464
		public unsafe YogaValue PaddingRight
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetPadding(this._ygNode, YogaEdge.Right));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1161810, RefRangeEnd = 1161812, XrefRangeStart = 1161805, XrefRangeEnd = 1161810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_PaddingRight_Public_set_Void_YogaValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000169 RID: 361 RVA: 0x00007480 File Offset: 0x00005680
		// (set) Token: 0x0600012E RID: 302 RVA: 0x000062B8 File Offset: 0x000044B8
		public unsafe YogaValue PaddingBottom
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetPadding(this._ygNode, YogaEdge.Bottom));
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1161817, RefRangeEnd = 1161819, XrefRangeStart = 1161812, XrefRangeEnd = 1161817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_PaddingBottom_Public_set_Void_YogaValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0000630C File Offset: 0x0000450C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1161819, XrefRangeEnd = 1161824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetStylePadding(YogaEdge edge, YogaValue value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref edge;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_SetStylePadding_Private_Void_YogaEdge_YogaValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000174 RID: 372 RVA: 0x00007594 File Offset: 0x00005794
		// (set) Token: 0x06000130 RID: 304 RVA: 0x00006374 File Offset: 0x00004574
		public unsafe float BorderLeftWidth
		{
			get
			{
				return Native.YGNodeStyleGetBorder(this._ygNode, YogaEdge.Left);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1161826, RefRangeEnd = 1161828, XrefRangeStart = 1161824, XrefRangeEnd = 1161826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_BorderLeftWidth_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000175 RID: 373 RVA: 0x000075B4 File Offset: 0x000057B4
		// (set) Token: 0x06000131 RID: 305 RVA: 0x000063C8 File Offset: 0x000045C8
		public unsafe float BorderTopWidth
		{
			get
			{
				return Native.YGNodeStyleGetBorder(this._ygNode, YogaEdge.Top);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1161830, RefRangeEnd = 1161832, XrefRangeStart = 1161828, XrefRangeEnd = 1161830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_BorderTopWidth_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000176 RID: 374 RVA: 0x000075D4 File Offset: 0x000057D4
		// (set) Token: 0x06000132 RID: 306 RVA: 0x0000641C File Offset: 0x0000461C
		public unsafe float BorderRightWidth
		{
			get
			{
				return Native.YGNodeStyleGetBorder(this._ygNode, YogaEdge.Right);
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1161834, RefRangeEnd = 1161836, XrefRangeStart = 1161832, XrefRangeEnd = 1161834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_BorderRightWidth_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000177 RID: 375 RVA: 0x000075F4 File Offset: 0x000057F4
		// (set) Token: 0x06000133 RID: 307 RVA: 0x00006470 File Offset: 0x00004670
		public unsafe float BorderBottomWidth
		{
			get
			{
				return Native.YGNodeStyleGetBorder(this._ygNode, YogaEdge.Bottom);
			}
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1161838, RefRangeEnd = 1161841, XrefRangeStart = 1161836, XrefRangeEnd = 1161838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_set_BorderBottomWidth_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000134 RID: 308 RVA: 0x000064C4 File Offset: 0x000046C4
		public unsafe float LayoutMarginLeft
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1161843, RefRangeEnd = 1161844, XrefRangeStart = 1161841, XrefRangeEnd = 1161843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_get_LayoutMarginLeft_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000135 RID: 309 RVA: 0x00006514 File Offset: 0x00004714
		public unsafe float LayoutMarginTop
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1161846, RefRangeEnd = 1161847, XrefRangeStart = 1161844, XrefRangeEnd = 1161846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_get_LayoutMarginTop_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x06000136 RID: 310 RVA: 0x00006564 File Offset: 0x00004764
		public unsafe float LayoutMarginRight
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1161849, RefRangeEnd = 1161850, XrefRangeStart = 1161847, XrefRangeEnd = 1161849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_get_LayoutMarginRight_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x06000137 RID: 311 RVA: 0x000065B4 File Offset: 0x000047B4
		public unsafe float LayoutMarginBottom
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1161852, RefRangeEnd = 1161853, XrefRangeStart = 1161850, XrefRangeEnd = 1161852, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_get_LayoutMarginBottom_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000138 RID: 312 RVA: 0x00006604 File Offset: 0x00004804
		public unsafe float LayoutPaddingLeft
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1161855, RefRangeEnd = 1161858, XrefRangeStart = 1161853, XrefRangeEnd = 1161855, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_get_LayoutPaddingLeft_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000139 RID: 313 RVA: 0x00006654 File Offset: 0x00004854
		public unsafe float LayoutPaddingTop
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1161860, RefRangeEnd = 1161863, XrefRangeStart = 1161858, XrefRangeEnd = 1161860, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_get_LayoutPaddingTop_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600013A RID: 314 RVA: 0x000066A4 File Offset: 0x000048A4
		public unsafe float LayoutPaddingRight
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1161865, RefRangeEnd = 1161867, XrefRangeStart = 1161863, XrefRangeEnd = 1161865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_get_LayoutPaddingRight_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600013B RID: 315 RVA: 0x000066F4 File Offset: 0x000048F4
		public unsafe float LayoutPaddingBottom
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1161869, RefRangeEnd = 1161871, XrefRangeStart = 1161867, XrefRangeEnd = 1161869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_get_LayoutPaddingBottom_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600013C RID: 316 RVA: 0x00006744 File Offset: 0x00004944
		public unsafe float LayoutBorderLeft
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1161873, RefRangeEnd = 1161874, XrefRangeStart = 1161871, XrefRangeEnd = 1161873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_get_LayoutBorderLeft_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600013D RID: 317 RVA: 0x00006794 File Offset: 0x00004994
		public unsafe float LayoutBorderTop
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1161876, RefRangeEnd = 1161877, XrefRangeStart = 1161874, XrefRangeEnd = 1161876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_get_LayoutBorderTop_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600013E RID: 318 RVA: 0x000067E4 File Offset: 0x000049E4
		public unsafe float LayoutBorderRight
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1161879, RefRangeEnd = 1161880, XrefRangeStart = 1161877, XrefRangeEnd = 1161879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_get_LayoutBorderRight_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600013F RID: 319 RVA: 0x00006834 File Offset: 0x00004A34
		public unsafe float LayoutBorderBottom
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1161882, RefRangeEnd = 1161883, XrefRangeStart = 1161880, XrefRangeEnd = 1161882, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(YogaNode.NativeMethodInfoPtr_get_LayoutBorderBottom_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00006884 File Offset: 0x00004A84
		// Note: this type is marked as 'beforefieldinit'.
		static YogaNode()
		{
			Il2CppClassPointerStore<YogaNode>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsNativeModule.dll", "UnityEngine.Yoga", "YogaNode");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<YogaNode>.NativeClassPtr);
			YogaNode.NativeFieldInfoPtr__ygNode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, "_ygNode");
			YogaNode.NativeFieldInfoPtr__config = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, "_config");
			YogaNode.NativeFieldInfoPtr__parent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, "_parent");
			YogaNode.NativeFieldInfoPtr__children = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, "_children");
			YogaNode.NativeFieldInfoPtr__measureFunction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, "_measureFunction");
			YogaNode.NativeFieldInfoPtr__baselineFunction = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, "_baselineFunction");
			YogaNode.NativeFieldInfoPtr__data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, "_data");
			YogaNode.NativeMethodInfoPtr__ctor_Public_Void_YogaConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663384);
			YogaNode.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663385);
			YogaNode.NativeMethodInfoPtr_set_Config_Internal_set_Void_YogaConfig_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663386);
			YogaNode.NativeMethodInfoPtr_get_IsDirty_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663387);
			YogaNode.NativeMethodInfoPtr_MarkDirty_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663388);
			YogaNode.NativeMethodInfoPtr_get_HasNewLayout_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663389);
			YogaNode.NativeMethodInfoPtr_get_IsMeasureDefined_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663390);
			YogaNode.NativeMethodInfoPtr_get_IsBaselineDefined_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663391);
			YogaNode.NativeMethodInfoPtr_CopyStyle_Public_Void_YogaNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663392);
			YogaNode.NativeMethodInfoPtr_set_FlexDirection_Public_set_Void_YogaFlexDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663393);
			YogaNode.NativeMethodInfoPtr_set_JustifyContent_Public_set_Void_YogaJustify_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663394);
			YogaNode.NativeMethodInfoPtr_set_Display_Public_set_Void_YogaDisplay_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663395);
			YogaNode.NativeMethodInfoPtr_set_AlignItems_Public_set_Void_YogaAlign_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663396);
			YogaNode.NativeMethodInfoPtr_set_AlignSelf_Public_set_Void_YogaAlign_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663397);
			YogaNode.NativeMethodInfoPtr_set_AlignContent_Public_set_Void_YogaAlign_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663398);
			YogaNode.NativeMethodInfoPtr_set_PositionType_Public_set_Void_YogaPositionType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663399);
			YogaNode.NativeMethodInfoPtr_set_Wrap_Public_set_Void_YogaWrap_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663400);
			YogaNode.NativeMethodInfoPtr_set_Flex_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663401);
			YogaNode.NativeMethodInfoPtr_set_FlexGrow_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663402);
			YogaNode.NativeMethodInfoPtr_set_FlexShrink_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663403);
			YogaNode.NativeMethodInfoPtr_set_FlexBasis_Public_set_Void_YogaValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663404);
			YogaNode.NativeMethodInfoPtr_set_Width_Public_set_Void_YogaValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663405);
			YogaNode.NativeMethodInfoPtr_set_Height_Public_set_Void_YogaValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663406);
			YogaNode.NativeMethodInfoPtr_set_MaxWidth_Public_set_Void_YogaValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663407);
			YogaNode.NativeMethodInfoPtr_set_MaxHeight_Public_set_Void_YogaValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663408);
			YogaNode.NativeMethodInfoPtr_set_MinWidth_Public_set_Void_YogaValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663409);
			YogaNode.NativeMethodInfoPtr_set_MinHeight_Public_set_Void_YogaValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663410);
			YogaNode.NativeMethodInfoPtr_get_LayoutX_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663411);
			YogaNode.NativeMethodInfoPtr_get_LayoutY_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663412);
			YogaNode.NativeMethodInfoPtr_get_LayoutRight_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663413);
			YogaNode.NativeMethodInfoPtr_get_LayoutBottom_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663414);
			YogaNode.NativeMethodInfoPtr_get_LayoutWidth_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663415);
			YogaNode.NativeMethodInfoPtr_get_LayoutHeight_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663416);
			YogaNode.NativeMethodInfoPtr_set_Overflow_Public_set_Void_YogaOverflow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663417);
			YogaNode.NativeMethodInfoPtr_get_Count_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663418);
			YogaNode.NativeMethodInfoPtr_MarkLayoutSeen_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663419);
			YogaNode.NativeMethodInfoPtr_Insert_Public_Void_Int32_YogaNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663420);
			YogaNode.NativeMethodInfoPtr_RemoveAt_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663421);
			YogaNode.NativeMethodInfoPtr_Clear_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663422);
			YogaNode.NativeMethodInfoPtr_SetMeasureFunction_Public_Void_MeasureFunction_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663423);
			YogaNode.NativeMethodInfoPtr_CalculateLayout_Public_Void_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663424);
			YogaNode.NativeMethodInfoPtr_MeasureInternal_Public_Static_YogaSize_YogaNode_Single_YogaMeasureMode_Single_YogaMeasureMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663425);
			YogaNode.NativeMethodInfoPtr_BaselineInternal_Public_Static_Single_YogaNode_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663426);
			YogaNode.NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_YogaNode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663427);
			YogaNode.NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663428);
			YogaNode.NativeMethodInfoPtr_set_Left_Public_set_Void_YogaValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663429);
			YogaNode.NativeMethodInfoPtr_set_Top_Public_set_Void_YogaValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663430);
			YogaNode.NativeMethodInfoPtr_set_Right_Public_set_Void_YogaValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663431);
			YogaNode.NativeMethodInfoPtr_set_Bottom_Public_set_Void_YogaValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663432);
			YogaNode.NativeMethodInfoPtr_SetStylePosition_Private_Void_YogaEdge_YogaValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663433);
			YogaNode.NativeMethodInfoPtr_set_MarginLeft_Public_set_Void_YogaValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663434);
			YogaNode.NativeMethodInfoPtr_set_MarginTop_Public_set_Void_YogaValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663435);
			YogaNode.NativeMethodInfoPtr_set_MarginRight_Public_set_Void_YogaValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663436);
			YogaNode.NativeMethodInfoPtr_set_MarginBottom_Public_set_Void_YogaValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663437);
			YogaNode.NativeMethodInfoPtr_SetStyleMargin_Private_Void_YogaEdge_YogaValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663438);
			YogaNode.NativeMethodInfoPtr_set_PaddingLeft_Public_set_Void_YogaValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663439);
			YogaNode.NativeMethodInfoPtr_set_PaddingTop_Public_set_Void_YogaValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663440);
			YogaNode.NativeMethodInfoPtr_set_PaddingRight_Public_set_Void_YogaValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663441);
			YogaNode.NativeMethodInfoPtr_set_PaddingBottom_Public_set_Void_YogaValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663442);
			YogaNode.NativeMethodInfoPtr_SetStylePadding_Private_Void_YogaEdge_YogaValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663443);
			YogaNode.NativeMethodInfoPtr_set_BorderLeftWidth_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663444);
			YogaNode.NativeMethodInfoPtr_set_BorderTopWidth_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663445);
			YogaNode.NativeMethodInfoPtr_set_BorderRightWidth_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663446);
			YogaNode.NativeMethodInfoPtr_set_BorderBottomWidth_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663447);
			YogaNode.NativeMethodInfoPtr_get_LayoutMarginLeft_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663448);
			YogaNode.NativeMethodInfoPtr_get_LayoutMarginTop_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663449);
			YogaNode.NativeMethodInfoPtr_get_LayoutMarginRight_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663450);
			YogaNode.NativeMethodInfoPtr_get_LayoutMarginBottom_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663451);
			YogaNode.NativeMethodInfoPtr_get_LayoutPaddingLeft_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663452);
			YogaNode.NativeMethodInfoPtr_get_LayoutPaddingTop_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663453);
			YogaNode.NativeMethodInfoPtr_get_LayoutPaddingRight_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663454);
			YogaNode.NativeMethodInfoPtr_get_LayoutPaddingBottom_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663455);
			YogaNode.NativeMethodInfoPtr_get_LayoutBorderLeft_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663456);
			YogaNode.NativeMethodInfoPtr_get_LayoutBorderTop_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663457);
			YogaNode.NativeMethodInfoPtr_get_LayoutBorderRight_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663458);
			YogaNode.NativeMethodInfoPtr_get_LayoutBorderBottom_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<YogaNode>.NativeClassPtr, 100663459);
		}

		// Token: 0x06000141 RID: 321 RVA: 0x000025A7 File Offset: 0x000007A7
		public YogaNode(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000142 RID: 322 RVA: 0x00006F30 File Offset: 0x00005130
		// (set) Token: 0x06000143 RID: 323 RVA: 0x00006F58 File Offset: 0x00005158
		public unsafe IntPtr _ygNode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(YogaNode.NativeFieldInfoPtr__ygNode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(YogaNode.NativeFieldInfoPtr__ygNode)) = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000144 RID: 324 RVA: 0x00006F7C File Offset: 0x0000517C
		// (set) Token: 0x06000145 RID: 325 RVA: 0x00006FB0 File Offset: 0x000051B0
		public unsafe YogaConfig _config
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(YogaNode.NativeFieldInfoPtr__config);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<YogaConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(YogaNode.NativeFieldInfoPtr__config), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000146 RID: 326 RVA: 0x00006FD8 File Offset: 0x000051D8
		// (set) Token: 0x06000147 RID: 327 RVA: 0x0000700C File Offset: 0x0000520C
		public unsafe WeakReference _parent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(YogaNode.NativeFieldInfoPtr__parent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<WeakReference>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(YogaNode.NativeFieldInfoPtr__parent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000148 RID: 328 RVA: 0x00007034 File Offset: 0x00005234
		// (set) Token: 0x06000149 RID: 329 RVA: 0x00007068 File Offset: 0x00005268
		public unsafe List<YogaNode> _children
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(YogaNode.NativeFieldInfoPtr__children);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<YogaNode>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(YogaNode.NativeFieldInfoPtr__children), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600014A RID: 330 RVA: 0x00007090 File Offset: 0x00005290
		// (set) Token: 0x0600014B RID: 331 RVA: 0x000070C4 File Offset: 0x000052C4
		public unsafe MeasureFunction _measureFunction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(YogaNode.NativeFieldInfoPtr__measureFunction);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MeasureFunction>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(YogaNode.NativeFieldInfoPtr__measureFunction), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600014C RID: 332 RVA: 0x000070EC File Offset: 0x000052EC
		// (set) Token: 0x0600014D RID: 333 RVA: 0x00007120 File Offset: 0x00005320
		public unsafe BaselineFunction _baselineFunction
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(YogaNode.NativeFieldInfoPtr__baselineFunction);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BaselineFunction>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(YogaNode.NativeFieldInfoPtr__baselineFunction), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600014E RID: 334 RVA: 0x00007148 File Offset: 0x00005348
		// (set) Token: 0x0600014F RID: 335 RVA: 0x0000717C File Offset: 0x0000537C
		public unsafe Object _data
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(YogaNode.NativeFieldInfoPtr__data);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(YogaNode.NativeFieldInfoPtr__data), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000154 RID: 340 RVA: 0x00007234 File Offset: 0x00005434
		// (set) Token: 0x06000155 RID: 341 RVA: 0x00007257 File Offset: 0x00005457
		public YogaValue Start
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetPosition(this._ygNode, YogaEdge.Start));
			}
			set
			{
				this.SetStylePosition(YogaEdge.Start, value);
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000156 RID: 342 RVA: 0x00007264 File Offset: 0x00005464
		// (set) Token: 0x06000157 RID: 343 RVA: 0x00007287 File Offset: 0x00005487
		public YogaValue End
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetPosition(this._ygNode, YogaEdge.End));
			}
			set
			{
				this.SetStylePosition(YogaEdge.End, value);
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600015C RID: 348 RVA: 0x00007324 File Offset: 0x00005524
		// (set) Token: 0x0600015D RID: 349 RVA: 0x00007347 File Offset: 0x00005547
		public YogaValue MarginStart
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetMargin(this._ygNode, YogaEdge.Start));
			}
			set
			{
				this.SetStyleMargin(YogaEdge.Start, value);
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600015E RID: 350 RVA: 0x00007354 File Offset: 0x00005554
		// (set) Token: 0x0600015F RID: 351 RVA: 0x00007377 File Offset: 0x00005577
		public YogaValue MarginEnd
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetMargin(this._ygNode, YogaEdge.End));
			}
			set
			{
				this.SetStyleMargin(YogaEdge.End, value);
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000160 RID: 352 RVA: 0x00007384 File Offset: 0x00005584
		// (set) Token: 0x06000161 RID: 353 RVA: 0x000073A7 File Offset: 0x000055A7
		public YogaValue MarginHorizontal
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetMargin(this._ygNode, YogaEdge.Horizontal));
			}
			set
			{
				this.SetStyleMargin(YogaEdge.Horizontal, value);
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000162 RID: 354 RVA: 0x000073B4 File Offset: 0x000055B4
		// (set) Token: 0x06000163 RID: 355 RVA: 0x000073D7 File Offset: 0x000055D7
		public YogaValue MarginVertical
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetMargin(this._ygNode, YogaEdge.Vertical));
			}
			set
			{
				this.SetStyleMargin(YogaEdge.Vertical, value);
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000164 RID: 356 RVA: 0x000073E4 File Offset: 0x000055E4
		// (set) Token: 0x06000165 RID: 357 RVA: 0x00007407 File Offset: 0x00005607
		public YogaValue Margin
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetMargin(this._ygNode, YogaEdge.All));
			}
			set
			{
				this.SetStyleMargin(YogaEdge.All, value);
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600016A RID: 362 RVA: 0x000074A4 File Offset: 0x000056A4
		// (set) Token: 0x0600016B RID: 363 RVA: 0x000074C7 File Offset: 0x000056C7
		public YogaValue PaddingStart
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetPadding(this._ygNode, YogaEdge.Start));
			}
			set
			{
				this.SetStylePadding(YogaEdge.Start, value);
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x0600016C RID: 364 RVA: 0x000074D4 File Offset: 0x000056D4
		// (set) Token: 0x0600016D RID: 365 RVA: 0x000074F7 File Offset: 0x000056F7
		public YogaValue PaddingEnd
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetPadding(this._ygNode, YogaEdge.End));
			}
			set
			{
				this.SetStylePadding(YogaEdge.End, value);
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600016E RID: 366 RVA: 0x00007504 File Offset: 0x00005704
		// (set) Token: 0x0600016F RID: 367 RVA: 0x00007527 File Offset: 0x00005727
		public YogaValue PaddingHorizontal
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetPadding(this._ygNode, YogaEdge.Horizontal));
			}
			set
			{
				this.SetStylePadding(YogaEdge.Horizontal, value);
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000170 RID: 368 RVA: 0x00007534 File Offset: 0x00005734
		// (set) Token: 0x06000171 RID: 369 RVA: 0x00007557 File Offset: 0x00005757
		public YogaValue PaddingVertical
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetPadding(this._ygNode, YogaEdge.Vertical));
			}
			set
			{
				this.SetStylePadding(YogaEdge.Vertical, value);
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000172 RID: 370 RVA: 0x00007564 File Offset: 0x00005764
		// (set) Token: 0x06000173 RID: 371 RVA: 0x00007587 File Offset: 0x00005787
		public YogaValue Padding
		{
			get
			{
				return YogaValue.MarshalValue(Native.YGNodeStyleGetPadding(this._ygNode, YogaEdge.All));
			}
			set
			{
				this.SetStylePadding(YogaEdge.All, value);
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00007614 File Offset: 0x00005814
		// (set) Token: 0x06000179 RID: 377 RVA: 0x00007632 File Offset: 0x00005832
		public float BorderStartWidth
		{
			get
			{
				return Native.YGNodeStyleGetBorder(this._ygNode, YogaEdge.Start);
			}
			set
			{
				Native.YGNodeStyleSetBorder(this._ygNode, YogaEdge.Start, value);
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00007644 File Offset: 0x00005844
		// (set) Token: 0x0600017B RID: 379 RVA: 0x00007662 File Offset: 0x00005862
		public float BorderEndWidth
		{
			get
			{
				return Native.YGNodeStyleGetBorder(this._ygNode, YogaEdge.End);
			}
			set
			{
				Native.YGNodeStyleSetBorder(this._ygNode, YogaEdge.End, value);
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600017C RID: 380 RVA: 0x00007674 File Offset: 0x00005874
		// (set) Token: 0x0600017D RID: 381 RVA: 0x00007692 File Offset: 0x00005892
		public float BorderWidth
		{
			get
			{
				return Native.YGNodeStyleGetBorder(this._ygNode, YogaEdge.All);
			}
			set
			{
				Native.YGNodeStyleSetBorder(this._ygNode, YogaEdge.All, value);
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x0600017E RID: 382 RVA: 0x000076A4 File Offset: 0x000058A4
		public float LayoutMarginStart
		{
			get
			{
				return Native.YGNodeLayoutGetMargin(this._ygNode, YogaEdge.Start);
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600017F RID: 383 RVA: 0x000076C4 File Offset: 0x000058C4
		public float LayoutMarginEnd
		{
			get
			{
				return Native.YGNodeLayoutGetMargin(this._ygNode, YogaEdge.End);
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000180 RID: 384 RVA: 0x000076E4 File Offset: 0x000058E4
		public float LayoutPaddingStart
		{
			get
			{
				return Native.YGNodeLayoutGetPadding(this._ygNode, YogaEdge.Start);
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000181 RID: 385 RVA: 0x00007704 File Offset: 0x00005904
		public float LayoutPaddingEnd
		{
			get
			{
				return Native.YGNodeLayoutGetPadding(this._ygNode, YogaEdge.End);
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000182 RID: 386 RVA: 0x00007724 File Offset: 0x00005924
		public float ComputedFlexBasis
		{
			get
			{
				return Native.YGNodeGetComputedFlexBasis(this._ygNode);
			}
		}

		// Token: 0x06000183 RID: 387 RVA: 0x00007741 File Offset: 0x00005941
		public void Reset()
		{
			this._measureFunction = null;
			this._baselineFunction = null;
			this._data = null;
			Native.YGSetManagedObject(this._ygNode, null);
			Native.YGNodeReset(this._ygNode);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0000778C File Offset: 0x0000598C
		public void MarkHasNewLayout()
		{
			Native.YGNodeSetHasNewLayout(this._ygNode, true);
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000186 RID: 390 RVA: 0x0000779C File Offset: 0x0000599C
		public YogaNode Parent
		{
			get
			{
				return (this._parent != null) ? this._parent.Target.TryCast<YogaNode>() : null;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000187 RID: 391 RVA: 0x000077CC File Offset: 0x000059CC
		// (set) Token: 0x06000188 RID: 392 RVA: 0x000077E9 File Offset: 0x000059E9
		public YogaDirection StyleDirection
		{
			get
			{
				return Native.YGNodeStyleGetDirection(this._ygNode);
			}
			set
			{
				Native.YGNodeStyleSetDirection(this._ygNode, value);
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600019A RID: 410 RVA: 0x00007A38 File Offset: 0x00005C38
		// (set) Token: 0x0600019B RID: 411 RVA: 0x00007A55 File Offset: 0x00005C55
		public float AspectRatio
		{
			get
			{
				return Native.YGNodeStyleGetAspectRatio(this._ygNode);
			}
			set
			{
				Native.YGNodeStyleSetAspectRatio(this._ygNode, value);
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600019C RID: 412 RVA: 0x00007A68 File Offset: 0x00005C68
		public YogaDirection LayoutDirection
		{
			get
			{
				return Native.YGNodeLayoutGetDirection(this._ygNode);
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600019E RID: 414 RVA: 0x00007AA8 File Offset: 0x00005CA8
		// (set) Token: 0x0600019F RID: 415 RVA: 0x00007AC0 File Offset: 0x00005CC0
		public Object Data
		{
			get
			{
				return this._data;
			}
			set
			{
				this._data = value;
			}
		}

		// Token: 0x17000063 RID: 99
		public YogaNode this[int index]
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00007AD8 File Offset: 0x00005CD8
		public bool ValuesEqual(float f1, float f2)
		{
			bool flag = float.IsNaN(f1) || float.IsNaN(f2);
			bool flag2;
			if (flag)
			{
				flag2 = float.IsNaN(f1) && float.IsNaN(f2);
			}
			else
			{
				flag2 = Math.Abs(f2 - f1) < float.Epsilon;
			}
			return flag2;
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00007B23 File Offset: 0x00005D23
		public void AddChild(YogaNode child)
		{
			this.Insert(this.Count, child);
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00007B34 File Offset: 0x00005D34
		public void RemoveChild(YogaNode child)
		{
			int num = this.IndexOf(child);
			bool flag = num >= 0;
			if (flag)
			{
				this.RemoveAt(num);
			}
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00007ACA File Offset: 0x00005CCA
		public int IndexOf(YogaNode node)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x00007B60 File Offset: 0x00005D60
		public void SetBaselineFunction(BaselineFunction baselineFunction)
		{
			this._baselineFunction = baselineFunction;
			bool flag = baselineFunction == null;
			if (flag)
			{
				bool flag2 = !this.IsMeasureDefined;
				if (flag2)
				{
					Native.YGSetManagedObject(this._ygNode, null);
				}
				Native.YGNodeRemoveBaselineFunc(this._ygNode);
			}
			else
			{
				Native.YGSetManagedObject(this._ygNode, this);
				Native.YGNodeSetBaselineFunc(this._ygNode);
			}
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x00007ACA File Offset: 0x00005CCA
		public string Print([Optional] YogaPrintOptions options)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x00007BC4 File Offset: 0x00005DC4
		public static int GetInstanceCount()
		{
			return Native.YGNodeGetInstanceCount();
		}

		// Token: 0x040000AE RID: 174
		private static readonly IntPtr NativeFieldInfoPtr__ygNode;

		// Token: 0x040000AF RID: 175
		private static readonly IntPtr NativeFieldInfoPtr__config;

		// Token: 0x040000B0 RID: 176
		private static readonly IntPtr NativeFieldInfoPtr__parent;

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeFieldInfoPtr__children;

		// Token: 0x040000B2 RID: 178
		private static readonly IntPtr NativeFieldInfoPtr__measureFunction;

		// Token: 0x040000B3 RID: 179
		private static readonly IntPtr NativeFieldInfoPtr__baselineFunction;

		// Token: 0x040000B4 RID: 180
		private static readonly IntPtr NativeFieldInfoPtr__data;

		// Token: 0x040000B5 RID: 181
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_YogaConfig_0;

		// Token: 0x040000B6 RID: 182
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x040000B7 RID: 183
		private static readonly IntPtr NativeMethodInfoPtr_set_Config_Internal_set_Void_YogaConfig_0;

		// Token: 0x040000B8 RID: 184
		private static readonly IntPtr NativeMethodInfoPtr_get_IsDirty_Public_get_Boolean_0;

		// Token: 0x040000B9 RID: 185
		private static readonly IntPtr NativeMethodInfoPtr_MarkDirty_Public_Virtual_New_Void_0;

		// Token: 0x040000BA RID: 186
		private static readonly IntPtr NativeMethodInfoPtr_get_HasNewLayout_Public_get_Boolean_0;

		// Token: 0x040000BB RID: 187
		private static readonly IntPtr NativeMethodInfoPtr_get_IsMeasureDefined_Public_get_Boolean_0;

		// Token: 0x040000BC RID: 188
		private static readonly IntPtr NativeMethodInfoPtr_get_IsBaselineDefined_Public_get_Boolean_0;

		// Token: 0x040000BD RID: 189
		private static readonly IntPtr NativeMethodInfoPtr_CopyStyle_Public_Void_YogaNode_0;

		// Token: 0x040000BE RID: 190
		private static readonly IntPtr NativeMethodInfoPtr_set_FlexDirection_Public_set_Void_YogaFlexDirection_0;

		// Token: 0x040000BF RID: 191
		private static readonly IntPtr NativeMethodInfoPtr_set_JustifyContent_Public_set_Void_YogaJustify_0;

		// Token: 0x040000C0 RID: 192
		private static readonly IntPtr NativeMethodInfoPtr_set_Display_Public_set_Void_YogaDisplay_0;

		// Token: 0x040000C1 RID: 193
		private static readonly IntPtr NativeMethodInfoPtr_set_AlignItems_Public_set_Void_YogaAlign_0;

		// Token: 0x040000C2 RID: 194
		private static readonly IntPtr NativeMethodInfoPtr_set_AlignSelf_Public_set_Void_YogaAlign_0;

		// Token: 0x040000C3 RID: 195
		private static readonly IntPtr NativeMethodInfoPtr_set_AlignContent_Public_set_Void_YogaAlign_0;

		// Token: 0x040000C4 RID: 196
		private static readonly IntPtr NativeMethodInfoPtr_set_PositionType_Public_set_Void_YogaPositionType_0;

		// Token: 0x040000C5 RID: 197
		private static readonly IntPtr NativeMethodInfoPtr_set_Wrap_Public_set_Void_YogaWrap_0;

		// Token: 0x040000C6 RID: 198
		private static readonly IntPtr NativeMethodInfoPtr_set_Flex_Public_set_Void_Single_0;

		// Token: 0x040000C7 RID: 199
		private static readonly IntPtr NativeMethodInfoPtr_set_FlexGrow_Public_set_Void_Single_0;

		// Token: 0x040000C8 RID: 200
		private static readonly IntPtr NativeMethodInfoPtr_set_FlexShrink_Public_set_Void_Single_0;

		// Token: 0x040000C9 RID: 201
		private static readonly IntPtr NativeMethodInfoPtr_set_FlexBasis_Public_set_Void_YogaValue_0;

		// Token: 0x040000CA RID: 202
		private static readonly IntPtr NativeMethodInfoPtr_set_Width_Public_set_Void_YogaValue_0;

		// Token: 0x040000CB RID: 203
		private static readonly IntPtr NativeMethodInfoPtr_set_Height_Public_set_Void_YogaValue_0;

		// Token: 0x040000CC RID: 204
		private static readonly IntPtr NativeMethodInfoPtr_set_MaxWidth_Public_set_Void_YogaValue_0;

		// Token: 0x040000CD RID: 205
		private static readonly IntPtr NativeMethodInfoPtr_set_MaxHeight_Public_set_Void_YogaValue_0;

		// Token: 0x040000CE RID: 206
		private static readonly IntPtr NativeMethodInfoPtr_set_MinWidth_Public_set_Void_YogaValue_0;

		// Token: 0x040000CF RID: 207
		private static readonly IntPtr NativeMethodInfoPtr_set_MinHeight_Public_set_Void_YogaValue_0;

		// Token: 0x040000D0 RID: 208
		private static readonly IntPtr NativeMethodInfoPtr_get_LayoutX_Public_get_Single_0;

		// Token: 0x040000D1 RID: 209
		private static readonly IntPtr NativeMethodInfoPtr_get_LayoutY_Public_get_Single_0;

		// Token: 0x040000D2 RID: 210
		private static readonly IntPtr NativeMethodInfoPtr_get_LayoutRight_Public_get_Single_0;

		// Token: 0x040000D3 RID: 211
		private static readonly IntPtr NativeMethodInfoPtr_get_LayoutBottom_Public_get_Single_0;

		// Token: 0x040000D4 RID: 212
		private static readonly IntPtr NativeMethodInfoPtr_get_LayoutWidth_Public_get_Single_0;

		// Token: 0x040000D5 RID: 213
		private static readonly IntPtr NativeMethodInfoPtr_get_LayoutHeight_Public_get_Single_0;

		// Token: 0x040000D6 RID: 214
		private static readonly IntPtr NativeMethodInfoPtr_set_Overflow_Public_set_Void_YogaOverflow_0;

		// Token: 0x040000D7 RID: 215
		private static readonly IntPtr NativeMethodInfoPtr_get_Count_Public_get_Int32_0;

		// Token: 0x040000D8 RID: 216
		private static readonly IntPtr NativeMethodInfoPtr_MarkLayoutSeen_Public_Void_0;

		// Token: 0x040000D9 RID: 217
		private static readonly IntPtr NativeMethodInfoPtr_Insert_Public_Void_Int32_YogaNode_0;

		// Token: 0x040000DA RID: 218
		private static readonly IntPtr NativeMethodInfoPtr_RemoveAt_Public_Void_Int32_0;

		// Token: 0x040000DB RID: 219
		private static readonly IntPtr NativeMethodInfoPtr_Clear_Public_Void_0;

		// Token: 0x040000DC RID: 220
		private static readonly IntPtr NativeMethodInfoPtr_SetMeasureFunction_Public_Void_MeasureFunction_0;

		// Token: 0x040000DD RID: 221
		private static readonly IntPtr NativeMethodInfoPtr_CalculateLayout_Public_Void_Single_Single_0;

		// Token: 0x040000DE RID: 222
		private static readonly IntPtr NativeMethodInfoPtr_MeasureInternal_Public_Static_YogaSize_YogaNode_Single_YogaMeasureMode_Single_YogaMeasureMode_0;

		// Token: 0x040000DF RID: 223
		private static readonly IntPtr NativeMethodInfoPtr_BaselineInternal_Public_Static_Single_YogaNode_Single_Single_0;

		// Token: 0x040000E0 RID: 224
		private static readonly IntPtr NativeMethodInfoPtr_GetEnumerator_Public_Virtual_Final_New_IEnumerator_1_YogaNode_0;

		// Token: 0x040000E1 RID: 225
		private static readonly IntPtr NativeMethodInfoPtr_System_Collections_IEnumerable_GetEnumerator_Private_Virtual_Final_New_IEnumerator_0;

		// Token: 0x040000E2 RID: 226
		private static readonly IntPtr NativeMethodInfoPtr_set_Left_Public_set_Void_YogaValue_0;

		// Token: 0x040000E3 RID: 227
		private static readonly IntPtr NativeMethodInfoPtr_set_Top_Public_set_Void_YogaValue_0;

		// Token: 0x040000E4 RID: 228
		private static readonly IntPtr NativeMethodInfoPtr_set_Right_Public_set_Void_YogaValue_0;

		// Token: 0x040000E5 RID: 229
		private static readonly IntPtr NativeMethodInfoPtr_set_Bottom_Public_set_Void_YogaValue_0;

		// Token: 0x040000E6 RID: 230
		private static readonly IntPtr NativeMethodInfoPtr_SetStylePosition_Private_Void_YogaEdge_YogaValue_0;

		// Token: 0x040000E7 RID: 231
		private static readonly IntPtr NativeMethodInfoPtr_set_MarginLeft_Public_set_Void_YogaValue_0;

		// Token: 0x040000E8 RID: 232
		private static readonly IntPtr NativeMethodInfoPtr_set_MarginTop_Public_set_Void_YogaValue_0;

		// Token: 0x040000E9 RID: 233
		private static readonly IntPtr NativeMethodInfoPtr_set_MarginRight_Public_set_Void_YogaValue_0;

		// Token: 0x040000EA RID: 234
		private static readonly IntPtr NativeMethodInfoPtr_set_MarginBottom_Public_set_Void_YogaValue_0;

		// Token: 0x040000EB RID: 235
		private static readonly IntPtr NativeMethodInfoPtr_SetStyleMargin_Private_Void_YogaEdge_YogaValue_0;

		// Token: 0x040000EC RID: 236
		private static readonly IntPtr NativeMethodInfoPtr_set_PaddingLeft_Public_set_Void_YogaValue_0;

		// Token: 0x040000ED RID: 237
		private static readonly IntPtr NativeMethodInfoPtr_set_PaddingTop_Public_set_Void_YogaValue_0;

		// Token: 0x040000EE RID: 238
		private static readonly IntPtr NativeMethodInfoPtr_set_PaddingRight_Public_set_Void_YogaValue_0;

		// Token: 0x040000EF RID: 239
		private static readonly IntPtr NativeMethodInfoPtr_set_PaddingBottom_Public_set_Void_YogaValue_0;

		// Token: 0x040000F0 RID: 240
		private static readonly IntPtr NativeMethodInfoPtr_SetStylePadding_Private_Void_YogaEdge_YogaValue_0;

		// Token: 0x040000F1 RID: 241
		private static readonly IntPtr NativeMethodInfoPtr_set_BorderLeftWidth_Public_set_Void_Single_0;

		// Token: 0x040000F2 RID: 242
		private static readonly IntPtr NativeMethodInfoPtr_set_BorderTopWidth_Public_set_Void_Single_0;

		// Token: 0x040000F3 RID: 243
		private static readonly IntPtr NativeMethodInfoPtr_set_BorderRightWidth_Public_set_Void_Single_0;

		// Token: 0x040000F4 RID: 244
		private static readonly IntPtr NativeMethodInfoPtr_set_BorderBottomWidth_Public_set_Void_Single_0;

		// Token: 0x040000F5 RID: 245
		private static readonly IntPtr NativeMethodInfoPtr_get_LayoutMarginLeft_Public_get_Single_0;

		// Token: 0x040000F6 RID: 246
		private static readonly IntPtr NativeMethodInfoPtr_get_LayoutMarginTop_Public_get_Single_0;

		// Token: 0x040000F7 RID: 247
		private static readonly IntPtr NativeMethodInfoPtr_get_LayoutMarginRight_Public_get_Single_0;

		// Token: 0x040000F8 RID: 248
		private static readonly IntPtr NativeMethodInfoPtr_get_LayoutMarginBottom_Public_get_Single_0;

		// Token: 0x040000F9 RID: 249
		private static readonly IntPtr NativeMethodInfoPtr_get_LayoutPaddingLeft_Public_get_Single_0;

		// Token: 0x040000FA RID: 250
		private static readonly IntPtr NativeMethodInfoPtr_get_LayoutPaddingTop_Public_get_Single_0;

		// Token: 0x040000FB RID: 251
		private static readonly IntPtr NativeMethodInfoPtr_get_LayoutPaddingRight_Public_get_Single_0;

		// Token: 0x040000FC RID: 252
		private static readonly IntPtr NativeMethodInfoPtr_get_LayoutPaddingBottom_Public_get_Single_0;

		// Token: 0x040000FD RID: 253
		private static readonly IntPtr NativeMethodInfoPtr_get_LayoutBorderLeft_Public_get_Single_0;

		// Token: 0x040000FE RID: 254
		private static readonly IntPtr NativeMethodInfoPtr_get_LayoutBorderTop_Public_get_Single_0;

		// Token: 0x040000FF RID: 255
		private static readonly IntPtr NativeMethodInfoPtr_get_LayoutBorderRight_Public_get_Single_0;

		// Token: 0x04000100 RID: 256
		private static readonly IntPtr NativeMethodInfoPtr_get_LayoutBorderBottom_Public_get_Single_0;

		// Token: 0x02000037 RID: 55
		public sealed class <>c__DisplayClass253_0
		{
		}
	}
}
