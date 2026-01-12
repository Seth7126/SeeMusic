using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Reflection;
using UnityEngine.TextCore.Text;
using UnityEngine.UIElements.StyleSheets;

namespace UnityEngine.UIElements
{
	// Token: 0x02000271 RID: 625
	public class InlineStyleAccess : StyleValueCollection
	{
		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x060020F6 RID: 8438 RVA: 0x0009BD30 File Offset: 0x00099F30
		// (set) Token: 0x060020F7 RID: 8439 RVA: 0x0009BD88 File Offset: 0x00099F88
		public unsafe VisualElement ve
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 29346, RefRangeEnd = 29354, XrefRangeStart = 29346, XrefRangeEnd = 29354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_get_ve_Private_get_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 29455, RefRangeEnd = 29456, XrefRangeStart = 29455, XrefRangeEnd = 29456, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_set_ve_Private_set_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060020F8 RID: 8440 RVA: 0x0009BDE4 File Offset: 0x00099FE4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 659295, RefRangeEnd = 659297, XrefRangeStart = 659285, XrefRangeEnd = 659295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe InlineStyleAccess(VisualElement ve)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr__ctor_Public_Void_VisualElement_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060020F9 RID: 8441 RVA: 0x0009BE48 File Offset: 0x0009A048
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659297, XrefRangeEnd = 659306, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void Finalize()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), InlineStyleAccess.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060020FA RID: 8442 RVA: 0x0009BE98 File Offset: 0x0009A098
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 659316, RefRangeEnd = 659317, XrefRangeStart = 659306, XrefRangeEnd = 659316, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetInlineRule(StyleSheet sheet, StyleRule rule)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(sheet);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(rule);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_SetInlineRule_Public_Void_StyleSheet_StyleRule_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060020FB RID: 8443 RVA: 0x0009BF0C File Offset: 0x0009A10C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 659355, RefRangeEnd = 659357, XrefRangeStart = 659317, XrefRangeEnd = 659355, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsValueSet(UnityEngine.UIElements.StyleSheets.StylePropertyId id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_IsValueSet_Public_Boolean_StylePropertyId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060020FC RID: 8444 RVA: 0x0009BF70 File Offset: 0x0009A170
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 659447, RefRangeEnd = 659449, XrefRangeStart = 659357, XrefRangeEnd = 659447, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyInlineStyles(ref ComputedStyle computedStyle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(computedStyle);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_ApplyInlineStyles_Public_Void_byref_ComputedStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000A32 RID: 2610
		// (get) Token: 0x060020FD RID: 8445 RVA: 0x0009BFCC File Offset: 0x0009A1CC
		// (set) Token: 0x06002161 RID: 8545 RVA: 0x0009E28C File Offset: 0x0009C48C
		public unsafe virtual StyleCursor UnityEngine.UIElements.IStyle.cursor
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659449, XrefRangeEnd = 659450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_get_cursor_Private_Virtual_Final_New_get_StyleCursor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new StyleCursor(intPtr);
			}
			set
			{
				bool flag = this.SetInlineCursor(value);
				if (flag)
				{
					this.ve.IncrementVersion(VersionChangeType.Styles);
				}
			}
		}

		// Token: 0x17000A33 RID: 2611
		// (get) Token: 0x060020FE RID: 8446 RVA: 0x0009C018 File Offset: 0x0009A218
		// (set) Token: 0x06002162 RID: 8546 RVA: 0x0009E2B8 File Offset: 0x0009C4B8
		public unsafe virtual StyleTextShadow UnityEngine.UIElements.IStyle.textShadow
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_get_textShadow_Private_Virtual_Final_New_get_StyleTextShadow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				bool flag = this.SetInlineTextShadow(value);
				if (flag)
				{
					this.ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles | VersionChangeType.Repaint);
				}
			}
		}

		// Token: 0x17000A34 RID: 2612
		// (get) Token: 0x060020FF RID: 8447 RVA: 0x0009C068 File Offset: 0x0009A268
		// (set) Token: 0x06002165 RID: 8549 RVA: 0x0009E2E4 File Offset: 0x0009C4E4
		public unsafe virtual StyleTransformOrigin UnityEngine.UIElements.IStyle.transformOrigin
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_get_transformOrigin_Private_Virtual_Final_New_get_StyleTransformOrigin_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				bool flag = this.SetInlineTransformOrigin(value);
				if (flag)
				{
					this.ve.IncrementVersion(VersionChangeType.Styles | VersionChangeType.Transform);
				}
			}
		}

		// Token: 0x17000A35 RID: 2613
		// (get) Token: 0x06002100 RID: 8448 RVA: 0x0009C0B8 File Offset: 0x0009A2B8
		// (set) Token: 0x06002101 RID: 8449 RVA: 0x0009C108 File Offset: 0x0009A308
		public unsafe virtual StyleTranslate UnityEngine.UIElements.IStyle.translate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_get_translate_Private_Virtual_Final_New_get_StyleTranslate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659450, XrefRangeEnd = 659462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_translate_Private_Virtual_Final_New_set_Void_StyleTranslate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A36 RID: 2614
		// (get) Token: 0x06002102 RID: 8450 RVA: 0x0009C15C File Offset: 0x0009A35C
		// (set) Token: 0x06002166 RID: 8550 RVA: 0x0009E310 File Offset: 0x0009C510
		public unsafe virtual StyleRotate UnityEngine.UIElements.IStyle.rotate
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_get_rotate_Private_Virtual_Final_New_get_StyleRotate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				bool flag = this.SetInlineRotate(value);
				if (flag)
				{
					this.ve.IncrementVersion(VersionChangeType.Styles | VersionChangeType.Transform);
				}
			}
		}

		// Token: 0x17000A37 RID: 2615
		// (get) Token: 0x06002103 RID: 8451 RVA: 0x0009C1AC File Offset: 0x0009A3AC
		// (set) Token: 0x06002167 RID: 8551 RVA: 0x0009E33C File Offset: 0x0009C53C
		public unsafe virtual StyleScale UnityEngine.UIElements.IStyle.scale
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_get_scale_Private_Virtual_Final_New_get_StyleScale_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				bool flag = this.SetInlineScale(value);
				if (flag)
				{
					this.ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles | VersionChangeType.Transform);
				}
			}
		}

		// Token: 0x06002104 RID: 8452 RVA: 0x0009C1FC File Offset: 0x0009A3FC
		[CallerCount(22)]
		[CachedScanResults(RefRangeStart = 659464, RefRangeEnd = 659486, XrefRangeStart = 659462, XrefRangeEnd = 659464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SetStyleValue(UnityEngine.UIElements.StyleSheets.StylePropertyId id, StyleLength inlineValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inlineValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_SetStyleValue_Private_Boolean_StylePropertyId_StyleLength_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002105 RID: 8453 RVA: 0x0009C274 File Offset: 0x0009A474
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 659488, RefRangeEnd = 659495, XrefRangeStart = 659486, XrefRangeEnd = 659488, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SetStyleValue(UnityEngine.UIElements.StyleSheets.StylePropertyId id, StyleFloat inlineValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inlineValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_SetStyleValue_Private_Boolean_StylePropertyId_StyleFloat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002106 RID: 8454 RVA: 0x0009C2EC File Offset: 0x0009A4EC
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 659497, RefRangeEnd = 659504, XrefRangeStart = 659495, XrefRangeEnd = 659497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SetStyleValue(UnityEngine.UIElements.StyleSheets.StylePropertyId id, StyleColor inlineValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref inlineValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_SetStyleValue_Private_Boolean_StylePropertyId_StyleColor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002107 RID: 8455 RVA: 0x0009C364 File Offset: 0x0009A564
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 659507, RefRangeEnd = 659511, XrefRangeStart = 659504, XrefRangeEnd = 659507, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SetStyleValue<T>(UnityEngine.UIElements.StyleSheets.StylePropertyId id, StyleEnum<T> inlineValue) where T : new()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(inlineValue));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.MethodInfoStoreGeneric_SetStyleValue_Private_Boolean_StylePropertyId_StyleEnum_1_T_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06002108 RID: 8456 RVA: 0x0009C3E4 File Offset: 0x0009A5E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659511, XrefRangeEnd = 659516, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SetInlineTranslate(StyleTranslate inlineValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref inlineValue;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_SetInlineTranslate_Private_Boolean_StyleTranslate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002109 RID: 8457 RVA: 0x0009C448 File Offset: 0x0009A648
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 659531, RefRangeEnd = 659532, XrefRangeStart = 659516, XrefRangeEnd = 659531, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyStyleTranslate(StyleTranslate translate)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref translate;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_ApplyStyleTranslate_Private_Void_StyleTranslate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600210A RID: 8458 RVA: 0x0009C49C File Offset: 0x0009A69C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659532, XrefRangeEnd = 659559, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyStyleValue(UnityEngine.UIElements.StyleSheets.StyleValue value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_ApplyStyleValue_Private_Void_StyleValue_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600210B RID: 8459 RVA: 0x0009C4F0 File Offset: 0x0009A6F0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 659571, RefRangeEnd = 659572, XrefRangeStart = 659559, XrefRangeEnd = 659571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool RemoveInlineStyle(UnityEngine.UIElements.StyleSheets.StylePropertyId id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_RemoveInlineStyle_Private_Boolean_StylePropertyId_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600210C RID: 8460 RVA: 0x0009C554 File Offset: 0x0009A754
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 659591, RefRangeEnd = 659592, XrefRangeStart = 659572, XrefRangeEnd = 659591, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ApplyFromComputedStyle(UnityEngine.UIElements.StyleSheets.StylePropertyId id, ref ComputedStyle newStyle)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtrNotNull(newStyle);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_ApplyFromComputedStyle_Private_Void_StylePropertyId_byref_ComputedStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600210D RID: 8461 RVA: 0x0009C5C4 File Offset: 0x0009A7C4
		[CallerCount(0)]
		public unsafe bool TryGetInlineCursor(ref StyleCursor value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtrNotNull(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_TryGetInlineCursor_Public_Boolean_byref_StyleCursor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600210E RID: 8462 RVA: 0x0009C62C File Offset: 0x0009A82C
		[CallerCount(0)]
		public unsafe bool TryGetInlineTextShadow(ref StyleTextShadow value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_TryGetInlineTextShadow_Public_Boolean_byref_StyleTextShadow_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600210F RID: 8463 RVA: 0x0009C690 File Offset: 0x0009A890
		[CallerCount(0)]
		public unsafe bool TryGetInlineTransformOrigin(ref StyleTransformOrigin value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_TryGetInlineTransformOrigin_Public_Boolean_byref_StyleTransformOrigin_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002110 RID: 8464 RVA: 0x0009C6F4 File Offset: 0x0009A8F4
		[CallerCount(0)]
		public unsafe bool TryGetInlineTranslate(ref StyleTranslate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_TryGetInlineTranslate_Public_Boolean_byref_StyleTranslate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002111 RID: 8465 RVA: 0x0009C758 File Offset: 0x0009A958
		[CallerCount(0)]
		public unsafe bool TryGetInlineRotate(ref StyleRotate value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_TryGetInlineRotate_Public_Boolean_byref_StyleRotate_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06002112 RID: 8466 RVA: 0x0009C7BC File Offset: 0x0009A9BC
		[CallerCount(0)]
		public unsafe bool TryGetInlineScale(ref StyleScale value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_TryGetInlineScale_Public_Boolean_byref_StyleScale_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000A38 RID: 2616
		// (get) Token: 0x0600217C RID: 8572 RVA: 0x0009ECF8 File Offset: 0x0009CEF8
		// (set) Token: 0x06002113 RID: 8467 RVA: 0x0009C820 File Offset: 0x0009AA20
		public unsafe virtual StyleColor UnityEngine.UIElements.IStyle.backgroundColor
		{
			get
			{
				return base.GetStyleColor(UnityEngine.UIElements.StyleSheets.StylePropertyId.BackgroundColor);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659592, XrefRangeEnd = 659594, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_backgroundColor_Private_Virtual_Final_New_set_Void_StyleColor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A39 RID: 2617
		// (get) Token: 0x0600217F RID: 8575 RVA: 0x0009ED6C File Offset: 0x0009CF6C
		// (set) Token: 0x06002114 RID: 8468 RVA: 0x0009C874 File Offset: 0x0009AA74
		public unsafe virtual StyleColor UnityEngine.UIElements.IStyle.borderBottomColor
		{
			get
			{
				return base.GetStyleColor(UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderBottomColor);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659594, XrefRangeEnd = 659596, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderBottomColor_Private_Virtual_Final_New_set_Void_StyleColor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A3A RID: 2618
		// (get) Token: 0x06002180 RID: 8576 RVA: 0x0009ED8C File Offset: 0x0009CF8C
		// (set) Token: 0x06002115 RID: 8469 RVA: 0x0009C8C8 File Offset: 0x0009AAC8
		public unsafe virtual StyleLength UnityEngine.UIElements.IStyle.borderBottomLeftRadius
		{
			get
			{
				return base.GetStyleLength(UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderBottomLeftRadius);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659596, XrefRangeEnd = 659598, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderBottomLeftRadius_Private_Virtual_Final_New_set_Void_StyleLength_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A3B RID: 2619
		// (get) Token: 0x06002181 RID: 8577 RVA: 0x0009EDAC File Offset: 0x0009CFAC
		// (set) Token: 0x06002116 RID: 8470 RVA: 0x0009C91C File Offset: 0x0009AB1C
		public unsafe virtual StyleLength UnityEngine.UIElements.IStyle.borderBottomRightRadius
		{
			get
			{
				return base.GetStyleLength(UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderBottomRightRadius);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659598, XrefRangeEnd = 659600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderBottomRightRadius_Private_Virtual_Final_New_set_Void_StyleLength_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A3C RID: 2620
		// (get) Token: 0x06002182 RID: 8578 RVA: 0x0009EDCC File Offset: 0x0009CFCC
		// (set) Token: 0x06002117 RID: 8471 RVA: 0x0009C970 File Offset: 0x0009AB70
		public unsafe virtual StyleFloat UnityEngine.UIElements.IStyle.borderBottomWidth
		{
			get
			{
				return base.GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderBottomWidth);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659600, XrefRangeEnd = 659605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderBottomWidth_Private_Virtual_Final_New_set_Void_StyleFloat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A3D RID: 2621
		// (get) Token: 0x06002183 RID: 8579 RVA: 0x0009EDEC File Offset: 0x0009CFEC
		// (set) Token: 0x06002118 RID: 8472 RVA: 0x0009C9C4 File Offset: 0x0009ABC4
		public unsafe virtual StyleColor UnityEngine.UIElements.IStyle.borderLeftColor
		{
			get
			{
				return base.GetStyleColor(UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderLeftColor);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659605, XrefRangeEnd = 659607, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderLeftColor_Private_Virtual_Final_New_set_Void_StyleColor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A3E RID: 2622
		// (get) Token: 0x06002184 RID: 8580 RVA: 0x0009EE0C File Offset: 0x0009D00C
		// (set) Token: 0x06002119 RID: 8473 RVA: 0x0009CA18 File Offset: 0x0009AC18
		public unsafe virtual StyleFloat UnityEngine.UIElements.IStyle.borderLeftWidth
		{
			get
			{
				return base.GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderLeftWidth);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659607, XrefRangeEnd = 659612, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderLeftWidth_Private_Virtual_Final_New_set_Void_StyleFloat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A3F RID: 2623
		// (get) Token: 0x06002185 RID: 8581 RVA: 0x0009EE2C File Offset: 0x0009D02C
		// (set) Token: 0x0600211A RID: 8474 RVA: 0x0009CA6C File Offset: 0x0009AC6C
		public unsafe virtual StyleColor UnityEngine.UIElements.IStyle.borderRightColor
		{
			get
			{
				return base.GetStyleColor(UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderRightColor);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659612, XrefRangeEnd = 659614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderRightColor_Private_Virtual_Final_New_set_Void_StyleColor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x06002186 RID: 8582 RVA: 0x0009EE4C File Offset: 0x0009D04C
		// (set) Token: 0x0600211B RID: 8475 RVA: 0x0009CAC0 File Offset: 0x0009ACC0
		public unsafe virtual StyleFloat UnityEngine.UIElements.IStyle.borderRightWidth
		{
			get
			{
				return base.GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderRightWidth);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659614, XrefRangeEnd = 659619, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderRightWidth_Private_Virtual_Final_New_set_Void_StyleFloat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x06002187 RID: 8583 RVA: 0x0009EE6C File Offset: 0x0009D06C
		// (set) Token: 0x0600211C RID: 8476 RVA: 0x0009CB14 File Offset: 0x0009AD14
		public unsafe virtual StyleColor UnityEngine.UIElements.IStyle.borderTopColor
		{
			get
			{
				return base.GetStyleColor(UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderTopColor);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659619, XrefRangeEnd = 659621, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderTopColor_Private_Virtual_Final_New_set_Void_StyleColor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A42 RID: 2626
		// (get) Token: 0x06002188 RID: 8584 RVA: 0x0009EE8C File Offset: 0x0009D08C
		// (set) Token: 0x0600211D RID: 8477 RVA: 0x0009CB68 File Offset: 0x0009AD68
		public unsafe virtual StyleLength UnityEngine.UIElements.IStyle.borderTopLeftRadius
		{
			get
			{
				return base.GetStyleLength(UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderTopLeftRadius);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659621, XrefRangeEnd = 659623, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderTopLeftRadius_Private_Virtual_Final_New_set_Void_StyleLength_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x06002189 RID: 8585 RVA: 0x0009EEAC File Offset: 0x0009D0AC
		// (set) Token: 0x0600211E RID: 8478 RVA: 0x0009CBBC File Offset: 0x0009ADBC
		public unsafe virtual StyleLength UnityEngine.UIElements.IStyle.borderTopRightRadius
		{
			get
			{
				return base.GetStyleLength(UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderTopRightRadius);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659623, XrefRangeEnd = 659625, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderTopRightRadius_Private_Virtual_Final_New_set_Void_StyleLength_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A44 RID: 2628
		// (get) Token: 0x0600218A RID: 8586 RVA: 0x0009EECC File Offset: 0x0009D0CC
		// (set) Token: 0x0600211F RID: 8479 RVA: 0x0009CC10 File Offset: 0x0009AE10
		public unsafe virtual StyleFloat UnityEngine.UIElements.IStyle.borderTopWidth
		{
			get
			{
				return base.GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.BorderTopWidth);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659625, XrefRangeEnd = 659630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderTopWidth_Private_Virtual_Final_New_set_Void_StyleFloat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A45 RID: 2629
		// (get) Token: 0x0600218B RID: 8587 RVA: 0x0009EEEC File Offset: 0x0009D0EC
		// (set) Token: 0x06002120 RID: 8480 RVA: 0x0009CC64 File Offset: 0x0009AE64
		public unsafe virtual StyleLength UnityEngine.UIElements.IStyle.bottom
		{
			get
			{
				return base.GetStyleLength(UnityEngine.UIElements.StyleSheets.StylePropertyId.Bottom);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659630, XrefRangeEnd = 659636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_bottom_Private_Virtual_Final_New_set_Void_StyleLength_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A46 RID: 2630
		// (get) Token: 0x0600218C RID: 8588 RVA: 0x0009EF0C File Offset: 0x0009D10C
		// (set) Token: 0x06002121 RID: 8481 RVA: 0x0009CCB8 File Offset: 0x0009AEB8
		public unsafe virtual StyleColor UnityEngine.UIElements.IStyle.color
		{
			get
			{
				return base.GetStyleColor(UnityEngine.UIElements.StyleSheets.StylePropertyId.Color);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659636, XrefRangeEnd = 659638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_color_Private_Virtual_Final_New_set_Void_StyleColor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A47 RID: 2631
		// (get) Token: 0x06002122 RID: 8482 RVA: 0x0009CD0C File Offset: 0x0009AF0C
		// (set) Token: 0x06002123 RID: 8483 RVA: 0x0009CD58 File Offset: 0x0009AF58
		public unsafe virtual StyleEnum<DisplayStyle> UnityEngine.UIElements.IStyle.display
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659638, XrefRangeEnd = 659647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_get_display_Private_Virtual_Final_New_get_StyleEnum_1_DisplayStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return new StyleEnum<DisplayStyle>(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659647, XrefRangeEnd = 659654, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_display_Private_Virtual_Final_New_set_Void_StyleEnum_1_DisplayStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A48 RID: 2632
		// (get) Token: 0x0600218D RID: 8589 RVA: 0x0009EF2C File Offset: 0x0009D12C
		// (set) Token: 0x06002124 RID: 8484 RVA: 0x0009CDB8 File Offset: 0x0009AFB8
		public unsafe virtual StyleLength UnityEngine.UIElements.IStyle.flexBasis
		{
			get
			{
				return base.GetStyleLength(UnityEngine.UIElements.StyleSheets.StylePropertyId.FlexBasis);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659654, XrefRangeEnd = 659660, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_flexBasis_Private_Virtual_Final_New_set_Void_StyleLength_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x0600218E RID: 8590 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x06002125 RID: 8485 RVA: 0x0009CE0C File Offset: 0x0009B00C
		public unsafe virtual StyleEnum<FlexDirection> UnityEngine.UIElements.IStyle.flexDirection
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659660, XrefRangeEnd = 659667, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_flexDirection_Private_Virtual_Final_New_set_Void_StyleEnum_1_FlexDirection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A4A RID: 2634
		// (get) Token: 0x0600218F RID: 8591 RVA: 0x0009EF4C File Offset: 0x0009D14C
		// (set) Token: 0x06002126 RID: 8486 RVA: 0x0009CE6C File Offset: 0x0009B06C
		public unsafe virtual StyleFloat UnityEngine.UIElements.IStyle.flexGrow
		{
			get
			{
				return base.GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.FlexGrow);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659667, XrefRangeEnd = 659672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_flexGrow_Private_Virtual_Final_New_set_Void_StyleFloat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A4B RID: 2635
		// (get) Token: 0x06002190 RID: 8592 RVA: 0x0009EF6C File Offset: 0x0009D16C
		// (set) Token: 0x06002127 RID: 8487 RVA: 0x0009CEC0 File Offset: 0x0009B0C0
		public unsafe virtual StyleFloat UnityEngine.UIElements.IStyle.flexShrink
		{
			get
			{
				return base.GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.FlexShrink);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659672, XrefRangeEnd = 659677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_flexShrink_Private_Virtual_Final_New_set_Void_StyleFloat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x06002193 RID: 8595 RVA: 0x0009EF8C File Offset: 0x0009D18C
		// (set) Token: 0x06002128 RID: 8488 RVA: 0x0009CF14 File Offset: 0x0009B114
		public unsafe virtual StyleLength UnityEngine.UIElements.IStyle.fontSize
		{
			get
			{
				return base.GetStyleLength(UnityEngine.UIElements.StyleSheets.StylePropertyId.FontSize);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659677, XrefRangeEnd = 659679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_fontSize_Private_Virtual_Final_New_set_Void_StyleLength_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A4D RID: 2637
		// (get) Token: 0x06002194 RID: 8596 RVA: 0x0009EFAC File Offset: 0x0009D1AC
		// (set) Token: 0x06002129 RID: 8489 RVA: 0x0009CF68 File Offset: 0x0009B168
		public unsafe virtual StyleLength UnityEngine.UIElements.IStyle.height
		{
			get
			{
				return base.GetStyleLength(UnityEngine.UIElements.StyleSheets.StylePropertyId.Height);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659679, XrefRangeEnd = 659685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_height_Private_Virtual_Final_New_set_Void_StyleLength_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A4E RID: 2638
		// (get) Token: 0x06002197 RID: 8599 RVA: 0x0009EFCC File Offset: 0x0009D1CC
		// (set) Token: 0x0600212A RID: 8490 RVA: 0x0009CFBC File Offset: 0x0009B1BC
		public unsafe virtual StyleLength UnityEngine.UIElements.IStyle.left
		{
			get
			{
				return base.GetStyleLength(UnityEngine.UIElements.StyleSheets.StylePropertyId.Left);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659685, XrefRangeEnd = 659691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_left_Private_Virtual_Final_New_set_Void_StyleLength_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A4F RID: 2639
		// (get) Token: 0x0600219A RID: 8602 RVA: 0x0009F040 File Offset: 0x0009D240
		// (set) Token: 0x0600212B RID: 8491 RVA: 0x0009D010 File Offset: 0x0009B210
		public unsafe virtual StyleLength UnityEngine.UIElements.IStyle.marginBottom
		{
			get
			{
				return base.GetStyleLength(UnityEngine.UIElements.StyleSheets.StylePropertyId.MarginBottom);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659691, XrefRangeEnd = 659697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_marginBottom_Private_Virtual_Final_New_set_Void_StyleLength_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A50 RID: 2640
		// (get) Token: 0x0600219B RID: 8603 RVA: 0x0009F060 File Offset: 0x0009D260
		// (set) Token: 0x0600212C RID: 8492 RVA: 0x0009D064 File Offset: 0x0009B264
		public unsafe virtual StyleLength UnityEngine.UIElements.IStyle.marginLeft
		{
			get
			{
				return base.GetStyleLength(UnityEngine.UIElements.StyleSheets.StylePropertyId.MarginLeft);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659697, XrefRangeEnd = 659703, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_marginLeft_Private_Virtual_Final_New_set_Void_StyleLength_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A51 RID: 2641
		// (get) Token: 0x0600219C RID: 8604 RVA: 0x0009F080 File Offset: 0x0009D280
		// (set) Token: 0x0600212D RID: 8493 RVA: 0x0009D0B8 File Offset: 0x0009B2B8
		public unsafe virtual StyleLength UnityEngine.UIElements.IStyle.marginRight
		{
			get
			{
				return base.GetStyleLength(UnityEngine.UIElements.StyleSheets.StylePropertyId.MarginRight);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659703, XrefRangeEnd = 659709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_marginRight_Private_Virtual_Final_New_set_Void_StyleLength_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A52 RID: 2642
		// (get) Token: 0x0600219D RID: 8605 RVA: 0x0009F0A0 File Offset: 0x0009D2A0
		// (set) Token: 0x0600212E RID: 8494 RVA: 0x0009D10C File Offset: 0x0009B30C
		public unsafe virtual StyleLength UnityEngine.UIElements.IStyle.marginTop
		{
			get
			{
				return base.GetStyleLength(UnityEngine.UIElements.StyleSheets.StylePropertyId.MarginTop);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659709, XrefRangeEnd = 659715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_marginTop_Private_Virtual_Final_New_set_Void_StyleLength_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A53 RID: 2643
		// (get) Token: 0x0600219E RID: 8606 RVA: 0x0009F0C0 File Offset: 0x0009D2C0
		// (set) Token: 0x0600212F RID: 8495 RVA: 0x0009D160 File Offset: 0x0009B360
		public unsafe virtual StyleLength UnityEngine.UIElements.IStyle.maxHeight
		{
			get
			{
				return base.GetStyleLength(UnityEngine.UIElements.StyleSheets.StylePropertyId.MaxHeight);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659715, XrefRangeEnd = 659721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_maxHeight_Private_Virtual_Final_New_set_Void_StyleLength_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A54 RID: 2644
		// (get) Token: 0x060021A3 RID: 8611 RVA: 0x0009F1C8 File Offset: 0x0009D3C8
		// (set) Token: 0x06002130 RID: 8496 RVA: 0x0009D1B4 File Offset: 0x0009B3B4
		public unsafe virtual StyleLength UnityEngine.UIElements.IStyle.minWidth
		{
			get
			{
				return base.GetStyleLength(UnityEngine.UIElements.StyleSheets.StylePropertyId.MinWidth);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659721, XrefRangeEnd = 659727, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_minWidth_Private_Virtual_Final_New_set_Void_StyleLength_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x060021A4 RID: 8612 RVA: 0x0009F1E8 File Offset: 0x0009D3E8
		// (set) Token: 0x06002131 RID: 8497 RVA: 0x0009D208 File Offset: 0x0009B408
		public unsafe virtual StyleFloat UnityEngine.UIElements.IStyle.opacity
		{
			get
			{
				return base.GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.Opacity);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659727, XrefRangeEnd = 659729, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_opacity_Private_Virtual_Final_New_set_Void_StyleFloat_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x060021A7 RID: 8615 RVA: 0x0009F208 File Offset: 0x0009D408
		// (set) Token: 0x06002132 RID: 8498 RVA: 0x0009D25C File Offset: 0x0009B45C
		public unsafe virtual StyleLength UnityEngine.UIElements.IStyle.paddingBottom
		{
			get
			{
				return base.GetStyleLength(UnityEngine.UIElements.StyleSheets.StylePropertyId.PaddingBottom);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659729, XrefRangeEnd = 659735, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_paddingBottom_Private_Virtual_Final_New_set_Void_StyleLength_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A57 RID: 2647
		// (get) Token: 0x060021A8 RID: 8616 RVA: 0x0009F228 File Offset: 0x0009D428
		// (set) Token: 0x06002133 RID: 8499 RVA: 0x0009D2B0 File Offset: 0x0009B4B0
		public unsafe virtual StyleLength UnityEngine.UIElements.IStyle.paddingLeft
		{
			get
			{
				return base.GetStyleLength(UnityEngine.UIElements.StyleSheets.StylePropertyId.PaddingLeft);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659735, XrefRangeEnd = 659741, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_paddingLeft_Private_Virtual_Final_New_set_Void_StyleLength_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x060021A9 RID: 8617 RVA: 0x0009F248 File Offset: 0x0009D448
		// (set) Token: 0x06002134 RID: 8500 RVA: 0x0009D304 File Offset: 0x0009B504
		public unsafe virtual StyleLength UnityEngine.UIElements.IStyle.paddingRight
		{
			get
			{
				return base.GetStyleLength(UnityEngine.UIElements.StyleSheets.StylePropertyId.PaddingRight);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659741, XrefRangeEnd = 659747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_paddingRight_Private_Virtual_Final_New_set_Void_StyleLength_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x06002135 RID: 8501 RVA: 0x0009D358 File Offset: 0x0009B558
		// (set) Token: 0x06002136 RID: 8502 RVA: 0x0009D3A8 File Offset: 0x0009B5A8
		public unsafe virtual StyleLength UnityEngine.UIElements.IStyle.paddingTop
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659747, XrefRangeEnd = 659749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_get_paddingTop_Private_Virtual_Final_New_get_StyleLength_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659749, XrefRangeEnd = 659755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_paddingTop_Private_Virtual_Final_New_set_Void_StyleLength_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x060021AA RID: 8618 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x06002137 RID: 8503 RVA: 0x0009D3FC File Offset: 0x0009B5FC
		public unsafe virtual StyleEnum<Position> UnityEngine.UIElements.IStyle.position
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659755, XrefRangeEnd = 659762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_position_Private_Virtual_Final_New_set_Void_StyleEnum_1_Position_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x060021AB RID: 8619 RVA: 0x0009F268 File Offset: 0x0009D468
		// (set) Token: 0x06002138 RID: 8504 RVA: 0x0009D45C File Offset: 0x0009B65C
		public unsafe virtual StyleLength UnityEngine.UIElements.IStyle.right
		{
			get
			{
				return base.GetStyleLength(UnityEngine.UIElements.StyleSheets.StylePropertyId.Right);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659762, XrefRangeEnd = 659768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_right_Private_Virtual_Final_New_set_Void_StyleLength_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x060021AE RID: 8622 RVA: 0x0009F288 File Offset: 0x0009D488
		// (set) Token: 0x06002139 RID: 8505 RVA: 0x0009D4B0 File Offset: 0x0009B6B0
		public unsafe virtual StyleLength UnityEngine.UIElements.IStyle.top
		{
			get
			{
				return base.GetStyleLength(UnityEngine.UIElements.StyleSheets.StylePropertyId.Top);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659768, XrefRangeEnd = 659774, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_top_Private_Virtual_Final_New_set_Void_StyleLength_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x060021AF RID: 8623 RVA: 0x0009F2A8 File Offset: 0x0009D4A8
		// (set) Token: 0x0600213A RID: 8506 RVA: 0x0009D504 File Offset: 0x0009B704
		public unsafe virtual StyleColor UnityEngine.UIElements.IStyle.unityBackgroundImageTintColor
		{
			get
			{
				return base.GetStyleColor(UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityBackgroundImageTintColor);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659774, XrefRangeEnd = 659776, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_unityBackgroundImageTintColor_Private_Virtual_Final_New_set_Void_StyleColor_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A5E RID: 2654
		// (get) Token: 0x060021CA RID: 8650 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x0600213B RID: 8507 RVA: 0x0009D558 File Offset: 0x0009B758
		public unsafe virtual StyleEnum<Visibility> UnityEngine.UIElements.IStyle.visibility
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659776, XrefRangeEnd = 659780, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(value));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_visibility_Private_Virtual_Final_New_set_Void_StyleEnum_1_Visibility_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000A5F RID: 2655
		// (get) Token: 0x0600213C RID: 8508 RVA: 0x0009D5B8 File Offset: 0x0009B7B8
		// (set) Token: 0x0600213D RID: 8509 RVA: 0x0009D608 File Offset: 0x0009B808
		public unsafe virtual StyleLength UnityEngine.UIElements.IStyle.width
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659780, XrefRangeEnd = 659782, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_get_width_Private_Virtual_Final_New_get_StyleLength_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 659782, XrefRangeEnd = 659788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_width_Private_Virtual_Final_New_set_Void_StyleLength_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600213E RID: 8510 RVA: 0x0009D65C File Offset: 0x0009B85C
		// Note: this type is marked as 'beforefieldinit'.
		static InlineStyleAccess()
		{
			Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "InlineStyleAccess");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr);
			InlineStyleAccess.NativeFieldInfoPtr_s_StylePropertyReader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, "s_StylePropertyReader");
			InlineStyleAccess.NativeFieldInfoPtr_m_ValuesManaged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, "m_ValuesManaged");
			InlineStyleAccess.NativeFieldInfoPtr_field_Private_VisualElement_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, "<ve>k__BackingField");
			InlineStyleAccess.NativeFieldInfoPtr_m_HasInlineCursor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, "m_HasInlineCursor");
			InlineStyleAccess.NativeFieldInfoPtr_m_InlineCursor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, "m_InlineCursor");
			InlineStyleAccess.NativeFieldInfoPtr_m_HasInlineTextShadow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, "m_HasInlineTextShadow");
			InlineStyleAccess.NativeFieldInfoPtr_m_InlineTextShadow = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, "m_InlineTextShadow");
			InlineStyleAccess.NativeFieldInfoPtr_m_HasInlineTransformOrigin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, "m_HasInlineTransformOrigin");
			InlineStyleAccess.NativeFieldInfoPtr_m_InlineTransformOrigin = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, "m_InlineTransformOrigin");
			InlineStyleAccess.NativeFieldInfoPtr_m_HasInlineTranslate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, "m_HasInlineTranslate");
			InlineStyleAccess.NativeFieldInfoPtr_m_InlineTranslateOperation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, "m_InlineTranslateOperation");
			InlineStyleAccess.NativeFieldInfoPtr_m_HasInlineRotate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, "m_HasInlineRotate");
			InlineStyleAccess.NativeFieldInfoPtr_m_InlineRotateOperation = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, "m_InlineRotateOperation");
			InlineStyleAccess.NativeFieldInfoPtr_m_HasInlineScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, "m_HasInlineScale");
			InlineStyleAccess.NativeFieldInfoPtr_m_InlineScale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, "m_InlineScale");
			InlineStyleAccess.NativeFieldInfoPtr_m_InlineRule = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, "m_InlineRule");
			InlineStyleAccess.NativeMethodInfoPtr_get_ve_Private_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667145);
			InlineStyleAccess.NativeMethodInfoPtr_set_ve_Private_set_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667146);
			InlineStyleAccess.NativeMethodInfoPtr__ctor_Public_Void_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667147);
			InlineStyleAccess.NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667148);
			InlineStyleAccess.NativeMethodInfoPtr_SetInlineRule_Public_Void_StyleSheet_StyleRule_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667149);
			InlineStyleAccess.NativeMethodInfoPtr_IsValueSet_Public_Boolean_StylePropertyId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667150);
			InlineStyleAccess.NativeMethodInfoPtr_ApplyInlineStyles_Public_Void_byref_ComputedStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667151);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_get_cursor_Private_Virtual_Final_New_get_StyleCursor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667152);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_get_textShadow_Private_Virtual_Final_New_get_StyleTextShadow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667153);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_get_transformOrigin_Private_Virtual_Final_New_get_StyleTransformOrigin_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667154);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_get_translate_Private_Virtual_Final_New_get_StyleTranslate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667155);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_translate_Private_Virtual_Final_New_set_Void_StyleTranslate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667156);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_get_rotate_Private_Virtual_Final_New_get_StyleRotate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667157);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_get_scale_Private_Virtual_Final_New_get_StyleScale_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667158);
			InlineStyleAccess.NativeMethodInfoPtr_SetStyleValue_Private_Boolean_StylePropertyId_StyleLength_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667159);
			InlineStyleAccess.NativeMethodInfoPtr_SetStyleValue_Private_Boolean_StylePropertyId_StyleFloat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667160);
			InlineStyleAccess.NativeMethodInfoPtr_SetStyleValue_Private_Boolean_StylePropertyId_StyleColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667161);
			InlineStyleAccess.NativeMethodInfoPtr_SetStyleValue_Private_Boolean_StylePropertyId_StyleEnum_1_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667162);
			InlineStyleAccess.NativeMethodInfoPtr_SetInlineTranslate_Private_Boolean_StyleTranslate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667163);
			InlineStyleAccess.NativeMethodInfoPtr_ApplyStyleTranslate_Private_Void_StyleTranslate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667164);
			InlineStyleAccess.NativeMethodInfoPtr_ApplyStyleValue_Private_Void_StyleValue_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667165);
			InlineStyleAccess.NativeMethodInfoPtr_RemoveInlineStyle_Private_Boolean_StylePropertyId_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667166);
			InlineStyleAccess.NativeMethodInfoPtr_ApplyFromComputedStyle_Private_Void_StylePropertyId_byref_ComputedStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667167);
			InlineStyleAccess.NativeMethodInfoPtr_TryGetInlineCursor_Public_Boolean_byref_StyleCursor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667168);
			InlineStyleAccess.NativeMethodInfoPtr_TryGetInlineTextShadow_Public_Boolean_byref_StyleTextShadow_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667169);
			InlineStyleAccess.NativeMethodInfoPtr_TryGetInlineTransformOrigin_Public_Boolean_byref_StyleTransformOrigin_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667170);
			InlineStyleAccess.NativeMethodInfoPtr_TryGetInlineTranslate_Public_Boolean_byref_StyleTranslate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667171);
			InlineStyleAccess.NativeMethodInfoPtr_TryGetInlineRotate_Public_Boolean_byref_StyleRotate_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667172);
			InlineStyleAccess.NativeMethodInfoPtr_TryGetInlineScale_Public_Boolean_byref_StyleScale_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667173);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_backgroundColor_Private_Virtual_Final_New_set_Void_StyleColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667174);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderBottomColor_Private_Virtual_Final_New_set_Void_StyleColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667175);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderBottomLeftRadius_Private_Virtual_Final_New_set_Void_StyleLength_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667176);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderBottomRightRadius_Private_Virtual_Final_New_set_Void_StyleLength_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667177);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderBottomWidth_Private_Virtual_Final_New_set_Void_StyleFloat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667178);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderLeftColor_Private_Virtual_Final_New_set_Void_StyleColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667179);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderLeftWidth_Private_Virtual_Final_New_set_Void_StyleFloat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667180);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderRightColor_Private_Virtual_Final_New_set_Void_StyleColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667181);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderRightWidth_Private_Virtual_Final_New_set_Void_StyleFloat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667182);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderTopColor_Private_Virtual_Final_New_set_Void_StyleColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667183);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderTopLeftRadius_Private_Virtual_Final_New_set_Void_StyleLength_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667184);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderTopRightRadius_Private_Virtual_Final_New_set_Void_StyleLength_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667185);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderTopWidth_Private_Virtual_Final_New_set_Void_StyleFloat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667186);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_bottom_Private_Virtual_Final_New_set_Void_StyleLength_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667187);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_color_Private_Virtual_Final_New_set_Void_StyleColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667188);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_get_display_Private_Virtual_Final_New_get_StyleEnum_1_DisplayStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667189);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_display_Private_Virtual_Final_New_set_Void_StyleEnum_1_DisplayStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667190);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_flexBasis_Private_Virtual_Final_New_set_Void_StyleLength_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667191);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_flexDirection_Private_Virtual_Final_New_set_Void_StyleEnum_1_FlexDirection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667192);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_flexGrow_Private_Virtual_Final_New_set_Void_StyleFloat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667193);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_flexShrink_Private_Virtual_Final_New_set_Void_StyleFloat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667194);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_fontSize_Private_Virtual_Final_New_set_Void_StyleLength_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667195);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_height_Private_Virtual_Final_New_set_Void_StyleLength_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667196);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_left_Private_Virtual_Final_New_set_Void_StyleLength_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667197);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_marginBottom_Private_Virtual_Final_New_set_Void_StyleLength_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667198);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_marginLeft_Private_Virtual_Final_New_set_Void_StyleLength_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667199);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_marginRight_Private_Virtual_Final_New_set_Void_StyleLength_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667200);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_marginTop_Private_Virtual_Final_New_set_Void_StyleLength_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667201);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_maxHeight_Private_Virtual_Final_New_set_Void_StyleLength_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667202);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_minWidth_Private_Virtual_Final_New_set_Void_StyleLength_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667203);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_opacity_Private_Virtual_Final_New_set_Void_StyleFloat_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667204);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_paddingBottom_Private_Virtual_Final_New_set_Void_StyleLength_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667205);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_paddingLeft_Private_Virtual_Final_New_set_Void_StyleLength_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667206);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_paddingRight_Private_Virtual_Final_New_set_Void_StyleLength_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667207);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_get_paddingTop_Private_Virtual_Final_New_get_StyleLength_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667208);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_paddingTop_Private_Virtual_Final_New_set_Void_StyleLength_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667209);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_position_Private_Virtual_Final_New_set_Void_StyleEnum_1_Position_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667210);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_right_Private_Virtual_Final_New_set_Void_StyleLength_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667211);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_top_Private_Virtual_Final_New_set_Void_StyleLength_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667212);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_unityBackgroundImageTintColor_Private_Virtual_Final_New_set_Void_StyleColor_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667213);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_visibility_Private_Virtual_Final_New_set_Void_StyleEnum_1_Visibility_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667214);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_get_width_Private_Virtual_Final_New_get_StyleLength_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667215);
			InlineStyleAccess.NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_width_Private_Virtual_Final_New_set_Void_StyleLength_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, 100667216);
		}

		// Token: 0x0600213F RID: 8511 RVA: 0x0009DD6C File Offset: 0x0009BF6C
		public InlineStyleAccess(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x06002140 RID: 8512 RVA: 0x0009DD78 File Offset: 0x0009BF78
		// (set) Token: 0x06002141 RID: 8513 RVA: 0x0009DDA3 File Offset: 0x0009BFA3
		public unsafe static UnityEngine.UIElements.StyleSheets.StylePropertyReader s_StylePropertyReader
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(InlineStyleAccess.NativeFieldInfoPtr_s_StylePropertyReader, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<UnityEngine.UIElements.StyleSheets.StylePropertyReader>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(InlineStyleAccess.NativeFieldInfoPtr_s_StylePropertyReader, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x06002142 RID: 8514 RVA: 0x0009DDB8 File Offset: 0x0009BFB8
		// (set) Token: 0x06002143 RID: 8515 RVA: 0x0009DDEC File Offset: 0x0009BFEC
		public unsafe List<UnityEngine.UIElements.StyleSheets.StyleValueManaged> m_ValuesManaged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.NativeFieldInfoPtr_m_ValuesManaged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<UnityEngine.UIElements.StyleSheets.StyleValueManaged>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.NativeFieldInfoPtr_m_ValuesManaged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x06002144 RID: 8516 RVA: 0x0009DE14 File Offset: 0x0009C014
		// (set) Token: 0x06002145 RID: 8517 RVA: 0x0009DE48 File Offset: 0x0009C048
		public unsafe VisualElement field_Private_VisualElement_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.NativeFieldInfoPtr_field_Private_VisualElement_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.NativeFieldInfoPtr_field_Private_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000A24 RID: 2596
		// (get) Token: 0x06002146 RID: 8518 RVA: 0x0009DE70 File Offset: 0x0009C070
		// (set) Token: 0x06002147 RID: 8519 RVA: 0x0009DE98 File Offset: 0x0009C098
		public unsafe bool m_HasInlineCursor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.NativeFieldInfoPtr_m_HasInlineCursor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.NativeFieldInfoPtr_m_HasInlineCursor)) = value;
			}
		}

		// Token: 0x17000A25 RID: 2597
		// (get) Token: 0x06002148 RID: 8520 RVA: 0x0009DEBC File Offset: 0x0009C0BC
		// (set) Token: 0x06002149 RID: 8521 RVA: 0x0009DEEE File Offset: 0x0009C0EE
		public StyleCursor m_InlineCursor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.NativeFieldInfoPtr_m_InlineCursor);
				return new StyleCursor(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<StyleCursor>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.NativeFieldInfoPtr_m_InlineCursor), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<StyleCursor>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000A26 RID: 2598
		// (get) Token: 0x0600214A RID: 8522 RVA: 0x0009DF24 File Offset: 0x0009C124
		// (set) Token: 0x0600214B RID: 8523 RVA: 0x0009DF4C File Offset: 0x0009C14C
		public unsafe bool m_HasInlineTextShadow
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.NativeFieldInfoPtr_m_HasInlineTextShadow);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.NativeFieldInfoPtr_m_HasInlineTextShadow)) = value;
			}
		}

		// Token: 0x17000A27 RID: 2599
		// (get) Token: 0x0600214C RID: 8524 RVA: 0x0009DF70 File Offset: 0x0009C170
		// (set) Token: 0x0600214D RID: 8525 RVA: 0x0009DF98 File Offset: 0x0009C198
		public unsafe StyleTextShadow m_InlineTextShadow
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.NativeFieldInfoPtr_m_InlineTextShadow);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.NativeFieldInfoPtr_m_InlineTextShadow)) = value;
			}
		}

		// Token: 0x17000A28 RID: 2600
		// (get) Token: 0x0600214E RID: 8526 RVA: 0x0009DFBC File Offset: 0x0009C1BC
		// (set) Token: 0x0600214F RID: 8527 RVA: 0x0009DFE4 File Offset: 0x0009C1E4
		public unsafe bool m_HasInlineTransformOrigin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.NativeFieldInfoPtr_m_HasInlineTransformOrigin);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.NativeFieldInfoPtr_m_HasInlineTransformOrigin)) = value;
			}
		}

		// Token: 0x17000A29 RID: 2601
		// (get) Token: 0x06002150 RID: 8528 RVA: 0x0009E008 File Offset: 0x0009C208
		// (set) Token: 0x06002151 RID: 8529 RVA: 0x0009E030 File Offset: 0x0009C230
		public unsafe StyleTransformOrigin m_InlineTransformOrigin
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.NativeFieldInfoPtr_m_InlineTransformOrigin);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.NativeFieldInfoPtr_m_InlineTransformOrigin)) = value;
			}
		}

		// Token: 0x17000A2A RID: 2602
		// (get) Token: 0x06002152 RID: 8530 RVA: 0x0009E054 File Offset: 0x0009C254
		// (set) Token: 0x06002153 RID: 8531 RVA: 0x0009E07C File Offset: 0x0009C27C
		public unsafe bool m_HasInlineTranslate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.NativeFieldInfoPtr_m_HasInlineTranslate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.NativeFieldInfoPtr_m_HasInlineTranslate)) = value;
			}
		}

		// Token: 0x17000A2B RID: 2603
		// (get) Token: 0x06002154 RID: 8532 RVA: 0x0009E0A0 File Offset: 0x0009C2A0
		// (set) Token: 0x06002155 RID: 8533 RVA: 0x0009E0C8 File Offset: 0x0009C2C8
		public unsafe StyleTranslate m_InlineTranslateOperation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.NativeFieldInfoPtr_m_InlineTranslateOperation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.NativeFieldInfoPtr_m_InlineTranslateOperation)) = value;
			}
		}

		// Token: 0x17000A2C RID: 2604
		// (get) Token: 0x06002156 RID: 8534 RVA: 0x0009E0EC File Offset: 0x0009C2EC
		// (set) Token: 0x06002157 RID: 8535 RVA: 0x0009E114 File Offset: 0x0009C314
		public unsafe bool m_HasInlineRotate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.NativeFieldInfoPtr_m_HasInlineRotate);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.NativeFieldInfoPtr_m_HasInlineRotate)) = value;
			}
		}

		// Token: 0x17000A2D RID: 2605
		// (get) Token: 0x06002158 RID: 8536 RVA: 0x0009E138 File Offset: 0x0009C338
		// (set) Token: 0x06002159 RID: 8537 RVA: 0x0009E160 File Offset: 0x0009C360
		public unsafe StyleRotate m_InlineRotateOperation
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.NativeFieldInfoPtr_m_InlineRotateOperation);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.NativeFieldInfoPtr_m_InlineRotateOperation)) = value;
			}
		}

		// Token: 0x17000A2E RID: 2606
		// (get) Token: 0x0600215A RID: 8538 RVA: 0x0009E184 File Offset: 0x0009C384
		// (set) Token: 0x0600215B RID: 8539 RVA: 0x0009E1AC File Offset: 0x0009C3AC
		public unsafe bool m_HasInlineScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.NativeFieldInfoPtr_m_HasInlineScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.NativeFieldInfoPtr_m_HasInlineScale)) = value;
			}
		}

		// Token: 0x17000A2F RID: 2607
		// (get) Token: 0x0600215C RID: 8540 RVA: 0x0009E1D0 File Offset: 0x0009C3D0
		// (set) Token: 0x0600215D RID: 8541 RVA: 0x0009E1F8 File Offset: 0x0009C3F8
		public unsafe StyleScale m_InlineScale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.NativeFieldInfoPtr_m_InlineScale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.NativeFieldInfoPtr_m_InlineScale)) = value;
			}
		}

		// Token: 0x17000A30 RID: 2608
		// (get) Token: 0x0600215E RID: 8542 RVA: 0x0009E21C File Offset: 0x0009C41C
		// (set) Token: 0x0600215F RID: 8543 RVA: 0x0009E24E File Offset: 0x0009C44E
		public InlineStyleAccess.InlineRule m_InlineRule
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.NativeFieldInfoPtr_m_InlineRule);
				return new InlineStyleAccess.InlineRule(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<InlineStyleAccess.InlineRule>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.NativeFieldInfoPtr_m_InlineRule), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<InlineStyleAccess.InlineRule>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x17000A60 RID: 2656
		// (get) Token: 0x06002160 RID: 8544 RVA: 0x0009E282 File Offset: 0x0009C482
		public InlineStyleAccess.InlineRule inlineRule
		{
			get
			{
				return this.m_InlineRule;
			}
		}

		// Token: 0x06002163 RID: 8547 RVA: 0x00003789 File Offset: 0x00001989
		public void SetStyleValueManaged(UnityEngine.UIElements.StyleSheets.StyleValueManaged value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002164 RID: 8548 RVA: 0x00003789 File Offset: 0x00001989
		public bool TryGetStyleValueManaged(UnityEngine.UIElements.StyleSheets.StylePropertyId id, ref UnityEngine.UIElements.StyleSheets.StyleValueManaged value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002168 RID: 8552 RVA: 0x0009E368 File Offset: 0x0009C568
		public bool SetStyleValue(UnityEngine.UIElements.StyleSheets.StylePropertyId id, StyleInt inlineValue)
		{
			UnityEngine.UIElements.StyleSheets.StyleValue styleValue = default(UnityEngine.UIElements.StyleSheets.StyleValue);
			bool flag = base.TryGetStyleValue(id, ref styleValue);
			if (flag)
			{
				bool flag2 = styleValue.number == (float)inlineValue.value && styleValue.keyword == inlineValue.keyword;
				if (flag2)
				{
					return false;
				}
			}
			else
			{
				bool flag3 = inlineValue.keyword == StyleKeyword.Null;
				if (flag3)
				{
					return false;
				}
			}
			styleValue.id = id;
			styleValue.keyword = inlineValue.keyword;
			styleValue.number = (float)inlineValue.value;
			base.SetStyleValue(styleValue);
			bool flag4 = inlineValue.keyword == StyleKeyword.Null;
			bool flag5;
			if (flag4)
			{
				flag5 = this.RemoveInlineStyle(id);
			}
			else
			{
				this.ApplyStyleValue(styleValue);
				flag5 = true;
			}
			return flag5;
		}

		// Token: 0x06002169 RID: 8553 RVA: 0x0009E424 File Offset: 0x0009C624
		public bool SetStyleValue(UnityEngine.UIElements.StyleSheets.StylePropertyId id, StyleBackground inlineValue)
		{
			UnityEngine.UIElements.StyleSheets.StyleValue styleValue = default(UnityEngine.UIElements.StyleSheets.StyleValue);
			bool flag = base.TryGetStyleValue(id, ref styleValue);
			Background background;
			if (flag)
			{
				VectorImage vectorImage = (styleValue.resource.IsAllocated ? styleValue.resource.Target.TryCast<VectorImage>() : null);
				Sprite sprite = (styleValue.resource.IsAllocated ? styleValue.resource.Target.TryCast<Sprite>() : null);
				Texture2D texture2D = (styleValue.resource.IsAllocated ? styleValue.resource.Target.TryCast<Texture2D>() : null);
				RenderTexture renderTexture = (styleValue.resource.IsAllocated ? styleValue.resource.Target.TryCast<RenderTexture>() : null);
				Object @object = vectorImage;
				background = inlineValue.value;
				bool flag2;
				if (@object == background.vectorImage)
				{
					Object object2 = texture2D;
					background = inlineValue.value;
					if (object2 == background.texture)
					{
						Object object3 = sprite;
						background = inlineValue.value;
						if (object3 == background.sprite)
						{
							Object object4 = renderTexture;
							background = inlineValue.value;
							if (object4 == background.renderTexture)
							{
								flag2 = styleValue.keyword == inlineValue.keyword;
								goto IL_011C;
							}
						}
					}
				}
				flag2 = false;
				IL_011C:
				bool flag3 = flag2;
				if (flag3)
				{
					return false;
				}
				bool isAllocated = styleValue.resource.IsAllocated;
				if (isAllocated)
				{
					styleValue.resource.Free();
				}
			}
			else
			{
				bool flag4 = inlineValue.keyword == StyleKeyword.Null;
				if (flag4)
				{
					return false;
				}
			}
			styleValue.id = id;
			styleValue.keyword = inlineValue.keyword;
			background = inlineValue.value;
			bool flag5 = background.vectorImage != null;
			if (flag5)
			{
				background = inlineValue.value;
				styleValue.resource = GCHandle.Alloc(background.vectorImage);
			}
			else
			{
				background = inlineValue.value;
				bool flag6 = background.sprite != null;
				if (flag6)
				{
					background = inlineValue.value;
					styleValue.resource = GCHandle.Alloc(background.sprite);
				}
				else
				{
					background = inlineValue.value;
					bool flag7 = background.texture != null;
					if (flag7)
					{
						background = inlineValue.value;
						styleValue.resource = GCHandle.Alloc(background.texture);
					}
					else
					{
						background = inlineValue.value;
						bool flag8 = background.renderTexture != null;
						if (flag8)
						{
							background = inlineValue.value;
							styleValue.resource = GCHandle.Alloc(background.renderTexture);
						}
						else
						{
							styleValue.resource = default(GCHandle);
						}
					}
				}
			}
			base.SetStyleValue(styleValue);
			bool flag9 = inlineValue.keyword == StyleKeyword.Null;
			bool flag10;
			if (flag9)
			{
				flag10 = this.RemoveInlineStyle(id);
			}
			else
			{
				this.ApplyStyleValue(styleValue);
				flag10 = true;
			}
			return flag10;
		}

		// Token: 0x0600216A RID: 8554 RVA: 0x0009E6DC File Offset: 0x0009C8DC
		public bool SetStyleValue(UnityEngine.UIElements.StyleSheets.StylePropertyId id, StyleFontDefinition inlineValue)
		{
			UnityEngine.UIElements.StyleSheets.StyleValue styleValue = default(UnityEngine.UIElements.StyleSheets.StyleValue);
			bool flag = base.TryGetStyleValue(id, ref styleValue);
			FontDefinition fontDefinition;
			if (flag)
			{
				Font font = (styleValue.resource.IsAllocated ? styleValue.resource.Target.TryCast<Font>() : null);
				FontAsset fontAsset = (styleValue.resource.IsAllocated ? styleValue.resource.Target.TryCast<FontAsset>() : null);
				Object @object = font;
				fontDefinition = inlineValue.value;
				bool flag2;
				if (@object == fontDefinition.font)
				{
					Object object2 = fontAsset;
					fontDefinition = inlineValue.value;
					if (object2 == fontDefinition.fontAsset)
					{
						flag2 = styleValue.keyword == inlineValue.keyword;
						goto IL_00A2;
					}
				}
				flag2 = false;
				IL_00A2:
				bool flag3 = flag2;
				if (flag3)
				{
					return false;
				}
				bool isAllocated = styleValue.resource.IsAllocated;
				if (isAllocated)
				{
					styleValue.resource.Free();
				}
			}
			else
			{
				bool flag4 = inlineValue.keyword == StyleKeyword.Null;
				if (flag4)
				{
					return false;
				}
			}
			styleValue.id = id;
			styleValue.keyword = inlineValue.keyword;
			fontDefinition = inlineValue.value;
			bool flag5 = fontDefinition.font != null;
			if (flag5)
			{
				fontDefinition = inlineValue.value;
				styleValue.resource = GCHandle.Alloc(fontDefinition.font);
			}
			else
			{
				fontDefinition = inlineValue.value;
				bool flag6 = fontDefinition.fontAsset != null;
				if (flag6)
				{
					fontDefinition = inlineValue.value;
					styleValue.resource = GCHandle.Alloc(fontDefinition.fontAsset);
				}
				else
				{
					styleValue.resource = default(GCHandle);
				}
			}
			base.SetStyleValue(styleValue);
			bool flag7 = inlineValue.keyword == StyleKeyword.Null;
			bool flag8;
			if (flag7)
			{
				flag8 = this.RemoveInlineStyle(id);
			}
			else
			{
				this.ApplyStyleValue(styleValue);
				flag8 = true;
			}
			return flag8;
		}

		// Token: 0x0600216B RID: 8555 RVA: 0x0009E8A0 File Offset: 0x0009CAA0
		public bool SetInlineCursor(StyleCursor inlineValue)
		{
			StyleCursor styleCursor = null;
			bool flag = this.TryGetInlineCursor(ref styleCursor);
			if (flag)
			{
				bool flag2 = styleCursor.value == inlineValue.value && styleCursor.keyword == inlineValue.keyword;
				if (flag2)
				{
					return false;
				}
			}
			else
			{
				bool flag3 = inlineValue.keyword == StyleKeyword.Null;
				if (flag3)
				{
					return false;
				}
			}
			styleCursor.value = inlineValue.value;
			styleCursor.keyword = inlineValue.keyword;
			bool flag4 = inlineValue.keyword == StyleKeyword.Null;
			bool flag5;
			if (flag4)
			{
				this.m_HasInlineCursor = false;
				flag5 = this.RemoveInlineStyle(UnityEngine.UIElements.StyleSheets.StylePropertyId.Cursor);
			}
			else
			{
				this.m_InlineCursor = styleCursor;
				this.m_HasInlineCursor = true;
				this.ApplyStyleCursor(styleCursor);
				flag5 = true;
			}
			return flag5;
		}

		// Token: 0x0600216C RID: 8556 RVA: 0x0009E96C File Offset: 0x0009CB6C
		public void ApplyStyleCursor(StyleCursor cursor)
		{
			this.ve.computedStyle.ApplyStyleCursor(cursor.value);
			BaseVisualElementPanel elementPanel = this.ve.elementPanel;
			bool flag = ((elementPanel != null) ? elementPanel.GetTopElementUnderPointer(PointerId.mousePointerId) : null) == this.ve;
			if (flag)
			{
				this.ve.elementPanel.cursorManager.SetCursor(cursor.value);
			}
		}

		// Token: 0x0600216D RID: 8557 RVA: 0x0009E9D8 File Offset: 0x0009CBD8
		public bool SetInlineTextShadow(StyleTextShadow inlineValue)
		{
			StyleTextShadow styleTextShadow = default(StyleTextShadow);
			bool flag = this.TryGetInlineTextShadow(ref styleTextShadow);
			if (flag)
			{
				bool flag2 = styleTextShadow.value == inlineValue.value && styleTextShadow.keyword == inlineValue.keyword;
				if (flag2)
				{
					return false;
				}
			}
			else
			{
				bool flag3 = inlineValue.keyword == StyleKeyword.Null;
				if (flag3)
				{
					return false;
				}
			}
			styleTextShadow.value = inlineValue.value;
			styleTextShadow.keyword = inlineValue.keyword;
			bool flag4 = inlineValue.keyword == StyleKeyword.Null;
			bool flag5;
			if (flag4)
			{
				this.m_HasInlineTextShadow = false;
				flag5 = this.RemoveInlineStyle(UnityEngine.UIElements.StyleSheets.StylePropertyId.TextShadow);
			}
			else
			{
				this.m_InlineTextShadow = styleTextShadow;
				this.m_HasInlineTextShadow = true;
				this.ApplyStyleTextShadow(styleTextShadow);
				flag5 = true;
			}
			return flag5;
		}

		// Token: 0x0600216E RID: 8558 RVA: 0x00003789 File Offset: 0x00001989
		public void ApplyStyleTextShadow(StyleTextShadow textShadow)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0600216F RID: 8559 RVA: 0x0009EAA4 File Offset: 0x0009CCA4
		public bool SetInlineTransformOrigin(StyleTransformOrigin inlineValue)
		{
			StyleTransformOrigin styleTransformOrigin = default(StyleTransformOrigin);
			bool flag = this.TryGetInlineTransformOrigin(ref styleTransformOrigin);
			if (flag)
			{
				bool flag2 = styleTransformOrigin.value == inlineValue.value && styleTransformOrigin.keyword == inlineValue.keyword;
				if (flag2)
				{
					return false;
				}
			}
			else
			{
				bool flag3 = inlineValue.keyword == StyleKeyword.Null;
				if (flag3)
				{
					return false;
				}
			}
			bool flag4 = inlineValue.keyword == StyleKeyword.Null;
			bool flag5;
			if (flag4)
			{
				this.m_HasInlineTransformOrigin = false;
				flag5 = this.RemoveInlineStyle(UnityEngine.UIElements.StyleSheets.StylePropertyId.TransformOrigin);
			}
			else
			{
				this.m_InlineTransformOrigin = inlineValue;
				this.m_HasInlineTransformOrigin = true;
				this.ApplyStyleTransformOrigin(inlineValue);
				flag5 = true;
			}
			return flag5;
		}

		// Token: 0x06002170 RID: 8560 RVA: 0x00003789 File Offset: 0x00001989
		public void ApplyStyleTransformOrigin(StyleTransformOrigin transformOrigin)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002171 RID: 8561 RVA: 0x0009EB50 File Offset: 0x0009CD50
		public bool SetInlineScale(StyleScale inlineValue)
		{
			StyleScale styleScale = default(StyleScale);
			bool flag = this.TryGetInlineScale(ref styleScale);
			if (flag)
			{
				bool flag2 = styleScale.value == inlineValue.value && styleScale.keyword == inlineValue.keyword;
				if (flag2)
				{
					return false;
				}
			}
			else
			{
				bool flag3 = inlineValue.keyword == StyleKeyword.Null;
				if (flag3)
				{
					return false;
				}
			}
			bool flag4 = inlineValue.keyword == StyleKeyword.Null;
			bool flag5;
			if (flag4)
			{
				this.m_HasInlineScale = false;
				flag5 = this.RemoveInlineStyle(UnityEngine.UIElements.StyleSheets.StylePropertyId.Scale);
			}
			else
			{
				this.m_InlineScale = inlineValue;
				this.m_HasInlineScale = true;
				this.ApplyStyleScale(inlineValue);
				flag5 = true;
			}
			return flag5;
		}

		// Token: 0x06002172 RID: 8562 RVA: 0x00003789 File Offset: 0x00001989
		public void ApplyStyleScale(StyleScale scale)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002173 RID: 8563 RVA: 0x0009EBFC File Offset: 0x0009CDFC
		public bool SetInlineRotate(StyleRotate inlineValue)
		{
			StyleRotate styleRotate = default(StyleRotate);
			bool flag = this.TryGetInlineRotate(ref styleRotate);
			if (flag)
			{
				bool flag2 = styleRotate.value == inlineValue.value && styleRotate.keyword == inlineValue.keyword;
				if (flag2)
				{
					return false;
				}
			}
			else
			{
				bool flag3 = inlineValue.keyword == StyleKeyword.Null;
				if (flag3)
				{
					return false;
				}
			}
			bool flag4 = inlineValue.keyword == StyleKeyword.Null;
			bool flag5;
			if (flag4)
			{
				this.m_HasInlineRotate = false;
				flag5 = this.RemoveInlineStyle(UnityEngine.UIElements.StyleSheets.StylePropertyId.Rotate);
			}
			else
			{
				this.m_InlineRotateOperation = inlineValue;
				this.m_HasInlineRotate = true;
				this.ApplyStyleRotate(inlineValue);
				flag5 = true;
			}
			return flag5;
		}

		// Token: 0x06002174 RID: 8564 RVA: 0x00003789 File Offset: 0x00001989
		public void ApplyStyleRotate(StyleRotate rotate)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06002175 RID: 8565 RVA: 0x0009ECA8 File Offset: 0x0009CEA8
		public void ApplyStyleValue(UnityEngine.UIElements.StyleSheets.StyleValueManaged value)
		{
			VisualElement.Hierarchy hierarchy = this.ve.hierarchy;
			VisualElement parent = hierarchy.parent;
			ref ComputedStyle ptr;
			if (parent != null)
			{
				ref ComputedStyle computedStyle = ref parent.computedStyle;
				ptr = parent.computedStyle;
			}
			else
			{
				ptr = UnityEngine.UIElements.StyleSheets.InitialStyle.Get();
			}
			ref ComputedStyle ptr2 = ref ptr;
			this.ve.computedStyle.ApplyStyleValueManaged(value, ref ptr2);
		}

		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x06002176 RID: 8566 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x06002177 RID: 8567 RVA: 0x00003789 File Offset: 0x00001989
		public StyleEnum<Align> UnityEngine.UIElements.IStyle.alignContent
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x06002178 RID: 8568 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x06002179 RID: 8569 RVA: 0x00003789 File Offset: 0x00001989
		public StyleEnum<Align> UnityEngine.UIElements.IStyle.alignItems
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x0600217A RID: 8570 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x0600217B RID: 8571 RVA: 0x00003789 File Offset: 0x00001989
		public StyleEnum<Align> UnityEngine.UIElements.IStyle.alignSelf
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000A64 RID: 2660
		// (get) Token: 0x0600217D RID: 8573 RVA: 0x0009ED18 File Offset: 0x0009CF18
		// (set) Token: 0x0600217E RID: 8574 RVA: 0x0009ED38 File Offset: 0x0009CF38
		public StyleBackground UnityEngine.UIElements.IStyle.backgroundImage
		{
			get
			{
				return base.GetStyleBackground(UnityEngine.UIElements.StyleSheets.StylePropertyId.BackgroundImage);
			}
			set
			{
				bool flag = this.SetStyleValue(UnityEngine.UIElements.StyleSheets.StylePropertyId.BackgroundImage, value);
				if (flag)
				{
					this.ve.IncrementVersion(VersionChangeType.Styles | VersionChangeType.Repaint);
				}
			}
		}

		// Token: 0x17000A65 RID: 2661
		// (get) Token: 0x06002191 RID: 8593 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x06002192 RID: 8594 RVA: 0x00003789 File Offset: 0x00001989
		public StyleEnum<Wrap> UnityEngine.UIElements.IStyle.flexWrap
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x06002195 RID: 8597 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x06002196 RID: 8598 RVA: 0x00003789 File Offset: 0x00001989
		public StyleEnum<Justify> UnityEngine.UIElements.IStyle.justifyContent
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000A67 RID: 2663
		// (get) Token: 0x06002198 RID: 8600 RVA: 0x0009EFEC File Offset: 0x0009D1EC
		// (set) Token: 0x06002199 RID: 8601 RVA: 0x0009F00C File Offset: 0x0009D20C
		public StyleLength UnityEngine.UIElements.IStyle.letterSpacing
		{
			get
			{
				return base.GetStyleLength(UnityEngine.UIElements.StyleSheets.StylePropertyId.LetterSpacing);
			}
			set
			{
				bool flag = this.SetStyleValue(UnityEngine.UIElements.StyleSheets.StylePropertyId.LetterSpacing, value);
				if (flag)
				{
					this.ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.StyleSheet | VersionChangeType.Styles | VersionChangeType.Repaint);
				}
			}
		}

		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x0600219F RID: 8607 RVA: 0x0009F0E0 File Offset: 0x0009D2E0
		// (set) Token: 0x060021A0 RID: 8608 RVA: 0x0009F100 File Offset: 0x0009D300
		public StyleLength UnityEngine.UIElements.IStyle.maxWidth
		{
			get
			{
				return base.GetStyleLength(UnityEngine.UIElements.StyleSheets.StylePropertyId.MaxWidth);
			}
			set
			{
				bool flag = this.SetStyleValue(UnityEngine.UIElements.StyleSheets.StylePropertyId.MaxWidth, value);
				if (flag)
				{
					this.ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
					this.ve.yogaNode.MaxWidth = this.ve.computedStyle.maxWidth.ToYogaValue();
				}
			}
		}

		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x060021A1 RID: 8609 RVA: 0x0009F154 File Offset: 0x0009D354
		// (set) Token: 0x060021A2 RID: 8610 RVA: 0x0009F174 File Offset: 0x0009D374
		public StyleLength UnityEngine.UIElements.IStyle.minHeight
		{
			get
			{
				return base.GetStyleLength(UnityEngine.UIElements.StyleSheets.StylePropertyId.MinHeight);
			}
			set
			{
				bool flag = this.SetStyleValue(UnityEngine.UIElements.StyleSheets.StylePropertyId.MinHeight, value);
				if (flag)
				{
					this.ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.Styles);
					this.ve.yogaNode.MinHeight = this.ve.computedStyle.minHeight.ToYogaValue();
				}
			}
		}

		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x060021A5 RID: 8613 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x060021A6 RID: 8614 RVA: 0x00003789 File Offset: 0x00001989
		public StyleEnum<Overflow> UnityEngine.UIElements.IStyle.overflow
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x060021AC RID: 8620 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x060021AD RID: 8621 RVA: 0x00003789 File Offset: 0x00001989
		public StyleEnum<TextOverflow> UnityEngine.UIElements.IStyle.textOverflow
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000A6C RID: 2668
		// (get) Token: 0x060021B0 RID: 8624 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x060021B1 RID: 8625 RVA: 0x00003789 File Offset: 0x00001989
		public StyleEnum<ScaleMode> UnityEngine.UIElements.IStyle.unityBackgroundScaleMode
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x060021B2 RID: 8626 RVA: 0x0009F2C8 File Offset: 0x0009D4C8
		// (set) Token: 0x060021B3 RID: 8627 RVA: 0x0009F2E8 File Offset: 0x0009D4E8
		public StyleFontDefinition UnityEngine.UIElements.IStyle.unityFontDefinition
		{
			get
			{
				return base.GetStyleFontDefinition(UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityFontDefinition);
			}
			set
			{
				bool flag = this.SetStyleValue(UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityFontDefinition, value);
				if (flag)
				{
					this.ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.StyleSheet | VersionChangeType.Styles | VersionChangeType.Repaint);
				}
			}
		}

		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x060021B4 RID: 8628 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x060021B5 RID: 8629 RVA: 0x00003789 File Offset: 0x00001989
		public StyleEnum<FontStyle> UnityEngine.UIElements.IStyle.unityFontStyleAndWeight
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x060021B6 RID: 8630 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x060021B7 RID: 8631 RVA: 0x00003789 File Offset: 0x00001989
		public StyleEnum<OverflowClipBox> UnityEngine.UIElements.IStyle.unityOverflowClipBox
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000A70 RID: 2672
		// (get) Token: 0x060021B8 RID: 8632 RVA: 0x0009F31C File Offset: 0x0009D51C
		// (set) Token: 0x060021B9 RID: 8633 RVA: 0x0009F33C File Offset: 0x0009D53C
		public StyleLength UnityEngine.UIElements.IStyle.unityParagraphSpacing
		{
			get
			{
				return base.GetStyleLength(UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityParagraphSpacing);
			}
			set
			{
				bool flag = this.SetStyleValue(UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityParagraphSpacing, value);
				if (flag)
				{
					this.ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.StyleSheet | VersionChangeType.Styles | VersionChangeType.Repaint);
				}
			}
		}

		// Token: 0x17000A71 RID: 2673
		// (get) Token: 0x060021BA RID: 8634 RVA: 0x0009F370 File Offset: 0x0009D570
		// (set) Token: 0x060021BB RID: 8635 RVA: 0x0009F390 File Offset: 0x0009D590
		public StyleInt UnityEngine.UIElements.IStyle.unitySliceBottom
		{
			get
			{
				return base.GetStyleInt(UnityEngine.UIElements.StyleSheets.StylePropertyId.UnitySliceBottom);
			}
			set
			{
				bool flag = this.SetStyleValue(UnityEngine.UIElements.StyleSheets.StylePropertyId.UnitySliceBottom, value);
				if (flag)
				{
					this.ve.IncrementVersion(VersionChangeType.Styles | VersionChangeType.Repaint);
				}
			}
		}

		// Token: 0x17000A72 RID: 2674
		// (get) Token: 0x060021BC RID: 8636 RVA: 0x0009F3C4 File Offset: 0x0009D5C4
		// (set) Token: 0x060021BD RID: 8637 RVA: 0x0009F3E4 File Offset: 0x0009D5E4
		public StyleInt UnityEngine.UIElements.IStyle.unitySliceLeft
		{
			get
			{
				return base.GetStyleInt(UnityEngine.UIElements.StyleSheets.StylePropertyId.UnitySliceLeft);
			}
			set
			{
				bool flag = this.SetStyleValue(UnityEngine.UIElements.StyleSheets.StylePropertyId.UnitySliceLeft, value);
				if (flag)
				{
					this.ve.IncrementVersion(VersionChangeType.Styles | VersionChangeType.Repaint);
				}
			}
		}

		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x060021BE RID: 8638 RVA: 0x0009F418 File Offset: 0x0009D618
		// (set) Token: 0x060021BF RID: 8639 RVA: 0x0009F438 File Offset: 0x0009D638
		public StyleInt UnityEngine.UIElements.IStyle.unitySliceRight
		{
			get
			{
				return base.GetStyleInt(UnityEngine.UIElements.StyleSheets.StylePropertyId.UnitySliceRight);
			}
			set
			{
				bool flag = this.SetStyleValue(UnityEngine.UIElements.StyleSheets.StylePropertyId.UnitySliceRight, value);
				if (flag)
				{
					this.ve.IncrementVersion(VersionChangeType.Styles | VersionChangeType.Repaint);
				}
			}
		}

		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x060021C0 RID: 8640 RVA: 0x0009F46C File Offset: 0x0009D66C
		// (set) Token: 0x060021C1 RID: 8641 RVA: 0x0009F48C File Offset: 0x0009D68C
		public StyleInt UnityEngine.UIElements.IStyle.unitySliceTop
		{
			get
			{
				return base.GetStyleInt(UnityEngine.UIElements.StyleSheets.StylePropertyId.UnitySliceTop);
			}
			set
			{
				bool flag = this.SetStyleValue(UnityEngine.UIElements.StyleSheets.StylePropertyId.UnitySliceTop, value);
				if (flag)
				{
					this.ve.IncrementVersion(VersionChangeType.Styles | VersionChangeType.Repaint);
				}
			}
		}

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x060021C2 RID: 8642 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x060021C3 RID: 8643 RVA: 0x00003789 File Offset: 0x00001989
		public StyleEnum<TextAnchor> UnityEngine.UIElements.IStyle.unityTextAlign
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x060021C4 RID: 8644 RVA: 0x0009F4C0 File Offset: 0x0009D6C0
		// (set) Token: 0x060021C5 RID: 8645 RVA: 0x0009F4E0 File Offset: 0x0009D6E0
		public StyleColor UnityEngine.UIElements.IStyle.unityTextOutlineColor
		{
			get
			{
				return base.GetStyleColor(UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityTextOutlineColor);
			}
			set
			{
				bool flag = this.SetStyleValue(UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityTextOutlineColor, value);
				if (flag)
				{
					this.ve.IncrementVersion(VersionChangeType.StyleSheet | VersionChangeType.Styles | VersionChangeType.Repaint);
				}
			}
		}

		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x060021C6 RID: 8646 RVA: 0x0009F514 File Offset: 0x0009D714
		// (set) Token: 0x060021C7 RID: 8647 RVA: 0x0009F534 File Offset: 0x0009D734
		public StyleFloat UnityEngine.UIElements.IStyle.unityTextOutlineWidth
		{
			get
			{
				return base.GetStyleFloat(UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityTextOutlineWidth);
			}
			set
			{
				bool flag = this.SetStyleValue(UnityEngine.UIElements.StyleSheets.StylePropertyId.UnityTextOutlineWidth, value);
				if (flag)
				{
					this.ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.StyleSheet | VersionChangeType.Styles | VersionChangeType.Repaint);
				}
			}
		}

		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x060021C8 RID: 8648 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x060021C9 RID: 8649 RVA: 0x00003789 File Offset: 0x00001989
		public StyleEnum<TextOverflowPosition> UnityEngine.UIElements.IStyle.unityTextOverflowPosition
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x060021CB RID: 8651 RVA: 0x00003789 File Offset: 0x00001989
		// (set) Token: 0x060021CC RID: 8652 RVA: 0x00003789 File Offset: 0x00001989
		public StyleEnum<WhiteSpace> UnityEngine.UIElements.IStyle.whiteSpace
		{
			get
			{
				throw new NotSupportedException("Method unstripping failed");
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x060021CD RID: 8653 RVA: 0x0009F568 File Offset: 0x0009D768
		// (set) Token: 0x060021CE RID: 8654 RVA: 0x0009F588 File Offset: 0x0009D788
		public StyleLength UnityEngine.UIElements.IStyle.wordSpacing
		{
			get
			{
				return base.GetStyleLength(UnityEngine.UIElements.StyleSheets.StylePropertyId.WordSpacing);
			}
			set
			{
				bool flag = this.SetStyleValue(UnityEngine.UIElements.StyleSheets.StylePropertyId.WordSpacing, value);
				if (flag)
				{
					this.ve.IncrementVersion(VersionChangeType.Layout | VersionChangeType.StyleSheet | VersionChangeType.Styles | VersionChangeType.Repaint);
				}
			}
		}

		// Token: 0x040016D5 RID: 5845
		private static readonly IntPtr NativeFieldInfoPtr_s_StylePropertyReader;

		// Token: 0x040016D6 RID: 5846
		private static readonly IntPtr NativeFieldInfoPtr_m_ValuesManaged;

		// Token: 0x040016D7 RID: 5847
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_VisualElement_0;

		// Token: 0x040016D8 RID: 5848
		private static readonly IntPtr NativeFieldInfoPtr_m_HasInlineCursor;

		// Token: 0x040016D9 RID: 5849
		private static readonly IntPtr NativeFieldInfoPtr_m_InlineCursor;

		// Token: 0x040016DA RID: 5850
		private static readonly IntPtr NativeFieldInfoPtr_m_HasInlineTextShadow;

		// Token: 0x040016DB RID: 5851
		private static readonly IntPtr NativeFieldInfoPtr_m_InlineTextShadow;

		// Token: 0x040016DC RID: 5852
		private static readonly IntPtr NativeFieldInfoPtr_m_HasInlineTransformOrigin;

		// Token: 0x040016DD RID: 5853
		private static readonly IntPtr NativeFieldInfoPtr_m_InlineTransformOrigin;

		// Token: 0x040016DE RID: 5854
		private static readonly IntPtr NativeFieldInfoPtr_m_HasInlineTranslate;

		// Token: 0x040016DF RID: 5855
		private static readonly IntPtr NativeFieldInfoPtr_m_InlineTranslateOperation;

		// Token: 0x040016E0 RID: 5856
		private static readonly IntPtr NativeFieldInfoPtr_m_HasInlineRotate;

		// Token: 0x040016E1 RID: 5857
		private static readonly IntPtr NativeFieldInfoPtr_m_InlineRotateOperation;

		// Token: 0x040016E2 RID: 5858
		private static readonly IntPtr NativeFieldInfoPtr_m_HasInlineScale;

		// Token: 0x040016E3 RID: 5859
		private static readonly IntPtr NativeFieldInfoPtr_m_InlineScale;

		// Token: 0x040016E4 RID: 5860
		private static readonly IntPtr NativeFieldInfoPtr_m_InlineRule;

		// Token: 0x040016E5 RID: 5861
		private static readonly IntPtr NativeMethodInfoPtr_get_ve_Private_get_VisualElement_0;

		// Token: 0x040016E6 RID: 5862
		private static readonly IntPtr NativeMethodInfoPtr_set_ve_Private_set_Void_VisualElement_0;

		// Token: 0x040016E7 RID: 5863
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_VisualElement_0;

		// Token: 0x040016E8 RID: 5864
		private static readonly IntPtr NativeMethodInfoPtr_Finalize_Protected_Virtual_Void_0;

		// Token: 0x040016E9 RID: 5865
		private static readonly IntPtr NativeMethodInfoPtr_SetInlineRule_Public_Void_StyleSheet_StyleRule_0;

		// Token: 0x040016EA RID: 5866
		private static readonly IntPtr NativeMethodInfoPtr_IsValueSet_Public_Boolean_StylePropertyId_0;

		// Token: 0x040016EB RID: 5867
		private static readonly IntPtr NativeMethodInfoPtr_ApplyInlineStyles_Public_Void_byref_ComputedStyle_0;

		// Token: 0x040016EC RID: 5868
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_get_cursor_Private_Virtual_Final_New_get_StyleCursor_0;

		// Token: 0x040016ED RID: 5869
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_get_textShadow_Private_Virtual_Final_New_get_StyleTextShadow_0;

		// Token: 0x040016EE RID: 5870
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_get_transformOrigin_Private_Virtual_Final_New_get_StyleTransformOrigin_0;

		// Token: 0x040016EF RID: 5871
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_get_translate_Private_Virtual_Final_New_get_StyleTranslate_0;

		// Token: 0x040016F0 RID: 5872
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_translate_Private_Virtual_Final_New_set_Void_StyleTranslate_0;

		// Token: 0x040016F1 RID: 5873
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_get_rotate_Private_Virtual_Final_New_get_StyleRotate_0;

		// Token: 0x040016F2 RID: 5874
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_get_scale_Private_Virtual_Final_New_get_StyleScale_0;

		// Token: 0x040016F3 RID: 5875
		private static readonly IntPtr NativeMethodInfoPtr_SetStyleValue_Private_Boolean_StylePropertyId_StyleLength_0;

		// Token: 0x040016F4 RID: 5876
		private static readonly IntPtr NativeMethodInfoPtr_SetStyleValue_Private_Boolean_StylePropertyId_StyleFloat_0;

		// Token: 0x040016F5 RID: 5877
		private static readonly IntPtr NativeMethodInfoPtr_SetStyleValue_Private_Boolean_StylePropertyId_StyleColor_0;

		// Token: 0x040016F6 RID: 5878
		private static readonly IntPtr NativeMethodInfoPtr_SetStyleValue_Private_Boolean_StylePropertyId_StyleEnum_1_T_0;

		// Token: 0x040016F7 RID: 5879
		private static readonly IntPtr NativeMethodInfoPtr_SetInlineTranslate_Private_Boolean_StyleTranslate_0;

		// Token: 0x040016F8 RID: 5880
		private static readonly IntPtr NativeMethodInfoPtr_ApplyStyleTranslate_Private_Void_StyleTranslate_0;

		// Token: 0x040016F9 RID: 5881
		private static readonly IntPtr NativeMethodInfoPtr_ApplyStyleValue_Private_Void_StyleValue_0;

		// Token: 0x040016FA RID: 5882
		private static readonly IntPtr NativeMethodInfoPtr_RemoveInlineStyle_Private_Boolean_StylePropertyId_0;

		// Token: 0x040016FB RID: 5883
		private static readonly IntPtr NativeMethodInfoPtr_ApplyFromComputedStyle_Private_Void_StylePropertyId_byref_ComputedStyle_0;

		// Token: 0x040016FC RID: 5884
		private static readonly IntPtr NativeMethodInfoPtr_TryGetInlineCursor_Public_Boolean_byref_StyleCursor_0;

		// Token: 0x040016FD RID: 5885
		private static readonly IntPtr NativeMethodInfoPtr_TryGetInlineTextShadow_Public_Boolean_byref_StyleTextShadow_0;

		// Token: 0x040016FE RID: 5886
		private static readonly IntPtr NativeMethodInfoPtr_TryGetInlineTransformOrigin_Public_Boolean_byref_StyleTransformOrigin_0;

		// Token: 0x040016FF RID: 5887
		private static readonly IntPtr NativeMethodInfoPtr_TryGetInlineTranslate_Public_Boolean_byref_StyleTranslate_0;

		// Token: 0x04001700 RID: 5888
		private static readonly IntPtr NativeMethodInfoPtr_TryGetInlineRotate_Public_Boolean_byref_StyleRotate_0;

		// Token: 0x04001701 RID: 5889
		private static readonly IntPtr NativeMethodInfoPtr_TryGetInlineScale_Public_Boolean_byref_StyleScale_0;

		// Token: 0x04001702 RID: 5890
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_backgroundColor_Private_Virtual_Final_New_set_Void_StyleColor_0;

		// Token: 0x04001703 RID: 5891
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderBottomColor_Private_Virtual_Final_New_set_Void_StyleColor_0;

		// Token: 0x04001704 RID: 5892
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderBottomLeftRadius_Private_Virtual_Final_New_set_Void_StyleLength_0;

		// Token: 0x04001705 RID: 5893
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderBottomRightRadius_Private_Virtual_Final_New_set_Void_StyleLength_0;

		// Token: 0x04001706 RID: 5894
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderBottomWidth_Private_Virtual_Final_New_set_Void_StyleFloat_0;

		// Token: 0x04001707 RID: 5895
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderLeftColor_Private_Virtual_Final_New_set_Void_StyleColor_0;

		// Token: 0x04001708 RID: 5896
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderLeftWidth_Private_Virtual_Final_New_set_Void_StyleFloat_0;

		// Token: 0x04001709 RID: 5897
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderRightColor_Private_Virtual_Final_New_set_Void_StyleColor_0;

		// Token: 0x0400170A RID: 5898
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderRightWidth_Private_Virtual_Final_New_set_Void_StyleFloat_0;

		// Token: 0x0400170B RID: 5899
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderTopColor_Private_Virtual_Final_New_set_Void_StyleColor_0;

		// Token: 0x0400170C RID: 5900
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderTopLeftRadius_Private_Virtual_Final_New_set_Void_StyleLength_0;

		// Token: 0x0400170D RID: 5901
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderTopRightRadius_Private_Virtual_Final_New_set_Void_StyleLength_0;

		// Token: 0x0400170E RID: 5902
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_borderTopWidth_Private_Virtual_Final_New_set_Void_StyleFloat_0;

		// Token: 0x0400170F RID: 5903
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_bottom_Private_Virtual_Final_New_set_Void_StyleLength_0;

		// Token: 0x04001710 RID: 5904
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_color_Private_Virtual_Final_New_set_Void_StyleColor_0;

		// Token: 0x04001711 RID: 5905
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_get_display_Private_Virtual_Final_New_get_StyleEnum_1_DisplayStyle_0;

		// Token: 0x04001712 RID: 5906
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_display_Private_Virtual_Final_New_set_Void_StyleEnum_1_DisplayStyle_0;

		// Token: 0x04001713 RID: 5907
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_flexBasis_Private_Virtual_Final_New_set_Void_StyleLength_0;

		// Token: 0x04001714 RID: 5908
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_flexDirection_Private_Virtual_Final_New_set_Void_StyleEnum_1_FlexDirection_0;

		// Token: 0x04001715 RID: 5909
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_flexGrow_Private_Virtual_Final_New_set_Void_StyleFloat_0;

		// Token: 0x04001716 RID: 5910
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_flexShrink_Private_Virtual_Final_New_set_Void_StyleFloat_0;

		// Token: 0x04001717 RID: 5911
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_fontSize_Private_Virtual_Final_New_set_Void_StyleLength_0;

		// Token: 0x04001718 RID: 5912
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_height_Private_Virtual_Final_New_set_Void_StyleLength_0;

		// Token: 0x04001719 RID: 5913
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_left_Private_Virtual_Final_New_set_Void_StyleLength_0;

		// Token: 0x0400171A RID: 5914
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_marginBottom_Private_Virtual_Final_New_set_Void_StyleLength_0;

		// Token: 0x0400171B RID: 5915
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_marginLeft_Private_Virtual_Final_New_set_Void_StyleLength_0;

		// Token: 0x0400171C RID: 5916
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_marginRight_Private_Virtual_Final_New_set_Void_StyleLength_0;

		// Token: 0x0400171D RID: 5917
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_marginTop_Private_Virtual_Final_New_set_Void_StyleLength_0;

		// Token: 0x0400171E RID: 5918
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_maxHeight_Private_Virtual_Final_New_set_Void_StyleLength_0;

		// Token: 0x0400171F RID: 5919
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_minWidth_Private_Virtual_Final_New_set_Void_StyleLength_0;

		// Token: 0x04001720 RID: 5920
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_opacity_Private_Virtual_Final_New_set_Void_StyleFloat_0;

		// Token: 0x04001721 RID: 5921
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_paddingBottom_Private_Virtual_Final_New_set_Void_StyleLength_0;

		// Token: 0x04001722 RID: 5922
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_paddingLeft_Private_Virtual_Final_New_set_Void_StyleLength_0;

		// Token: 0x04001723 RID: 5923
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_paddingRight_Private_Virtual_Final_New_set_Void_StyleLength_0;

		// Token: 0x04001724 RID: 5924
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_get_paddingTop_Private_Virtual_Final_New_get_StyleLength_0;

		// Token: 0x04001725 RID: 5925
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_paddingTop_Private_Virtual_Final_New_set_Void_StyleLength_0;

		// Token: 0x04001726 RID: 5926
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_position_Private_Virtual_Final_New_set_Void_StyleEnum_1_Position_0;

		// Token: 0x04001727 RID: 5927
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_right_Private_Virtual_Final_New_set_Void_StyleLength_0;

		// Token: 0x04001728 RID: 5928
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_top_Private_Virtual_Final_New_set_Void_StyleLength_0;

		// Token: 0x04001729 RID: 5929
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_unityBackgroundImageTintColor_Private_Virtual_Final_New_set_Void_StyleColor_0;

		// Token: 0x0400172A RID: 5930
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_visibility_Private_Virtual_Final_New_set_Void_StyleEnum_1_Visibility_0;

		// Token: 0x0400172B RID: 5931
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_get_width_Private_Virtual_Final_New_get_StyleLength_0;

		// Token: 0x0400172C RID: 5932
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_IStyle_set_width_Private_Virtual_Final_New_set_Void_StyleLength_0;

		// Token: 0x02000272 RID: 626
		public sealed class InlineRule : ValueType
		{
			// Token: 0x060021CF RID: 8655 RVA: 0x0009F5BC File Offset: 0x0009D7BC
			// Note: this type is marked as 'beforefieldinit'.
			static InlineRule()
			{
				Il2CppClassPointerStore<InlineStyleAccess.InlineRule>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr, "InlineRule");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<InlineStyleAccess.InlineRule>.NativeClassPtr);
				InlineStyleAccess.InlineRule.NativeFieldInfoPtr_sheet = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InlineStyleAccess.InlineRule>.NativeClassPtr, "sheet");
				InlineStyleAccess.InlineRule.NativeFieldInfoPtr_rule = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InlineStyleAccess.InlineRule>.NativeClassPtr, "rule");
				InlineStyleAccess.InlineRule.NativeFieldInfoPtr_propertyIds = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<InlineStyleAccess.InlineRule>.NativeClassPtr, "propertyIds");
			}

			// Token: 0x060021D0 RID: 8656 RVA: 0x0000679C File Offset: 0x0000499C
			public InlineRule(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060021D1 RID: 8657 RVA: 0x0009F623 File Offset: 0x0009D823
			public InlineRule()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<InlineStyleAccess.InlineRule>.NativeClassPtr))
			{
			}

			// Token: 0x17000A7B RID: 2683
			// (get) Token: 0x060021D2 RID: 8658 RVA: 0x0009F638 File Offset: 0x0009D838
			// (set) Token: 0x060021D3 RID: 8659 RVA: 0x0009F66C File Offset: 0x0009D86C
			public unsafe StyleSheet sheet
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.InlineRule.NativeFieldInfoPtr_sheet);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleSheet>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.InlineRule.NativeFieldInfoPtr_sheet), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A7C RID: 2684
			// (get) Token: 0x060021D4 RID: 8660 RVA: 0x0009F694 File Offset: 0x0009D894
			// (set) Token: 0x060021D5 RID: 8661 RVA: 0x0009F6C8 File Offset: 0x0009D8C8
			public unsafe StyleRule rule
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.InlineRule.NativeFieldInfoPtr_rule);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<StyleRule>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.InlineRule.NativeFieldInfoPtr_rule), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000A7D RID: 2685
			// (get) Token: 0x060021D6 RID: 8662 RVA: 0x0009F6F0 File Offset: 0x0009D8F0
			// (set) Token: 0x060021D7 RID: 8663 RVA: 0x0009F724 File Offset: 0x0009D924
			public unsafe Il2CppStructArray<UnityEngine.UIElements.StyleSheets.StylePropertyId> propertyIds
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.InlineRule.NativeFieldInfoPtr_propertyIds);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<UnityEngine.UIElements.StyleSheets.StylePropertyId>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(InlineStyleAccess.InlineRule.NativeFieldInfoPtr_propertyIds), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400172D RID: 5933
			private static readonly IntPtr NativeFieldInfoPtr_sheet;

			// Token: 0x0400172E RID: 5934
			private static readonly IntPtr NativeFieldInfoPtr_rule;

			// Token: 0x0400172F RID: 5935
			private static readonly IntPtr NativeFieldInfoPtr_propertyIds;
		}

		// Token: 0x02000273 RID: 627
		private sealed class MethodInfoStoreGeneric_SetStyleValue_Private_Boolean_StylePropertyId_StyleEnum_1_T_0<T>
		{
			// Token: 0x04001730 RID: 5936
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(InlineStyleAccess.NativeMethodInfoPtr_SetStyleValue_Private_Boolean_StylePropertyId_StyleEnum_1_T_0, Il2CppClassPointerStore<InlineStyleAccess>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
