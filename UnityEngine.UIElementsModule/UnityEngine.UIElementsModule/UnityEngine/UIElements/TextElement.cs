using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020000BC RID: 188
	public class TextElement : BindableElement
	{
		// Token: 0x06000960 RID: 2400 RVA: 0x000311B0 File Offset: 0x0002F3B0
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 631691, RefRangeEnd = 631698, XrefRangeStart = 631660, XrefRangeEnd = 631691, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe TextElement()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextElement>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextElement.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000961 RID: 2401 RVA: 0x000311FC File Offset: 0x0002F3FC
		// (set) Token: 0x06000962 RID: 2402 RVA: 0x00031254 File Offset: 0x0002F454
		public unsafe ITextHandle textHandle
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextElement.NativeMethodInfoPtr_get_textHandle_Internal_get_ITextHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ITextHandle>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextElement.NativeMethodInfoPtr_set_textHandle_Internal_set_Void_ITextHandle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000963 RID: 2403 RVA: 0x000312B0 File Offset: 0x0002F4B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631698, XrefRangeEnd = 631721, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void HandleEvent(EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextElement.NativeMethodInfoPtr_HandleEvent_Public_Virtual_Void_EventBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000964 RID: 2404 RVA: 0x00031314 File Offset: 0x0002F514
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631721, XrefRangeEnd = 631722, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnGeometryChanged(GeometryChangedEvent e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextElement.NativeMethodInfoPtr_OnGeometryChanged_Private_Void_GeometryChangedEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000965 RID: 2405 RVA: 0x00031370 File Offset: 0x0002F570
		// (set) Token: 0x06000966 RID: 2406 RVA: 0x000313C8 File Offset: 0x0002F5C8
		public unsafe virtual string text
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631722, XrefRangeEnd = 631725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextElement.NativeMethodInfoPtr_get_text_Public_Virtual_New_get_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631725, XrefRangeEnd = 631728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextElement.NativeMethodInfoPtr_set_text_Public_Virtual_New_set_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000967 RID: 2407 RVA: 0x0003142C File Offset: 0x0002F62C
		// (set) Token: 0x06000968 RID: 2408 RVA: 0x0003147C File Offset: 0x0002F67C
		public unsafe bool enableRichText
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 631728, RefRangeEnd = 631729, XrefRangeStart = 631728, XrefRangeEnd = 631728, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextElement.NativeMethodInfoPtr_get_enableRichText_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631729, XrefRangeEnd = 631730, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextElement.NativeMethodInfoPtr_set_enableRichText_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000969 RID: 2409 RVA: 0x000314D0 File Offset: 0x0002F6D0
		// (set) Token: 0x0600096A RID: 2410 RVA: 0x00031520 File Offset: 0x0002F720
		public unsafe bool displayTooltipWhenElided
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextElement.NativeMethodInfoPtr_get_displayTooltipWhenElided_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631730, XrefRangeEnd = 631732, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextElement.NativeMethodInfoPtr_set_displayTooltipWhenElided_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x0600096B RID: 2411 RVA: 0x00031574 File Offset: 0x0002F774
		// (set) Token: 0x0600096C RID: 2412 RVA: 0x000315C4 File Offset: 0x0002F7C4
		public unsafe bool isElided
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextElement.NativeMethodInfoPtr_get_isElided_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextElement.NativeMethodInfoPtr_set_isElided_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x00031618 File Offset: 0x0002F818
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631732, XrefRangeEnd = 631750, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnGenerateVisualContent(MeshGenerationContext mgc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mgc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextElement.NativeMethodInfoPtr_OnGenerateVisualContent_Private_Void_MeshGenerationContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x00031674 File Offset: 0x0002F874
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 631793, RefRangeEnd = 631794, XrefRangeStart = 631750, XrefRangeEnd = 631793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe string ElideText(string drawText, string ellipsisText, float width, TextOverflowPosition textOverflowPosition)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(drawText);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(ellipsisText);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref textOverflowPosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextElement.NativeMethodInfoPtr_ElideText_Internal_String_String_String_Single_TextOverflowPosition_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x00031714 File Offset: 0x0002F914
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631794, XrefRangeEnd = 631795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateTooltip()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextElement.NativeMethodInfoPtr_UpdateTooltip_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x00031758 File Offset: 0x0002F958
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 631815, RefRangeEnd = 631819, XrefRangeStart = 631795, XrefRangeEnd = 631815, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateVisibleText()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextElement.NativeMethodInfoPtr_UpdateVisibleText_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000971 RID: 2417 RVA: 0x0003179C File Offset: 0x0002F99C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631819, XrefRangeEnd = 631825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ShouldElide()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextElement.NativeMethodInfoPtr_ShouldElide_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000972 RID: 2418 RVA: 0x000317EC File Offset: 0x0002F9EC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 631828, RefRangeEnd = 631829, XrefRangeStart = 631825, XrefRangeEnd = 631828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool TextLibraryCanElide()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextElement.NativeMethodInfoPtr_TextLibraryCanElide_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000973 RID: 2419 RVA: 0x0003183C File Offset: 0x0002FA3C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 631830, RefRangeEnd = 631832, XrefRangeStart = 631829, XrefRangeEnd = 631830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 MeasureTextSize(string textToMeasure, float width, VisualElement.MeasureMode widthMode, float height, VisualElement.MeasureMode heightMode)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(textToMeasure);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref width;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref widthMode;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref height;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref heightMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextElement.NativeMethodInfoPtr_MeasureTextSize_Public_Vector2_String_Single_MeasureMode_Single_MeasureMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000974 RID: 2420 RVA: 0x000318F0 File Offset: 0x0002FAF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631832, XrefRangeEnd = 631833, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextElement.NativeMethodInfoPtr_DoMeasure_FamOrAssem_Virtual_Vector2_Single_MeasureMode_Single_MeasureMode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000975 RID: 2421 RVA: 0x00031998 File Offset: 0x0002FB98
		// (set) Token: 0x06000976 RID: 2422 RVA: 0x000319E4 File Offset: 0x0002FBE4
		public unsafe virtual string UnityEngine.UIElements.INotifyValueChanged<System.String>.value
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631833, XrefRangeEnd = 631835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextElement.NativeMethodInfoPtr_UnityEngine_UIElements_INotifyValueChanged_System_String__get_value_Private_Virtual_Final_New_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631835, XrefRangeEnd = 631842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextElement.NativeMethodInfoPtr_UnityEngine_UIElements_INotifyValueChanged_System_String__set_value_Private_Virtual_Final_New_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000977 RID: 2423 RVA: 0x00031A40 File Offset: 0x0002FC40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 631842, XrefRangeEnd = 631848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void UnityEngine_UIElements_INotifyValueChanged_System_String__SetValueWithoutNotify(string newValue)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(newValue);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextElement.NativeMethodInfoPtr_UnityEngine_UIElements_INotifyValueChanged_System_String__SetValueWithoutNotify_Private_Virtual_Final_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000978 RID: 2424 RVA: 0x00031A9C File Offset: 0x0002FC9C
		// Note: this type is marked as 'beforefieldinit'.
		static TextElement()
		{
			Il2CppClassPointerStore<TextElement>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "TextElement");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextElement>.NativeClassPtr);
			TextElement.NativeFieldInfoPtr_ussClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElement>.NativeClassPtr, "ussClassName");
			TextElement.NativeFieldInfoPtr_m_TextHandle = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElement>.NativeClassPtr, "m_TextHandle");
			TextElement.NativeFieldInfoPtr_maxTextVertices = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElement>.NativeClassPtr, "maxTextVertices");
			TextElement.NativeFieldInfoPtr_m_Text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElement>.NativeClassPtr, "m_Text");
			TextElement.NativeFieldInfoPtr_m_EnableRichText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElement>.NativeClassPtr, "m_EnableRichText");
			TextElement.NativeFieldInfoPtr_m_DisplayTooltipWhenElided = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElement>.NativeClassPtr, "m_DisplayTooltipWhenElided");
			TextElement.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElement>.NativeClassPtr, "<isElided>k__BackingField");
			TextElement.NativeFieldInfoPtr_k_EllipsisText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElement>.NativeClassPtr, "k_EllipsisText");
			TextElement.NativeFieldInfoPtr_m_WasElided = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElement>.NativeClassPtr, "m_WasElided");
			TextElement.NativeFieldInfoPtr_m_UpdateTextParams = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElement>.NativeClassPtr, "m_UpdateTextParams");
			TextElement.NativeFieldInfoPtr_m_TextParams = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElement>.NativeClassPtr, "m_TextParams");
			TextElement.NativeFieldInfoPtr_m_PreviousTextParamsHashCode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElement>.NativeClassPtr, "m_PreviousTextParamsHashCode");
			TextElement.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextElement>.NativeClassPtr, 100664482);
			TextElement.NativeMethodInfoPtr_get_textHandle_Internal_get_ITextHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextElement>.NativeClassPtr, 100664483);
			TextElement.NativeMethodInfoPtr_set_textHandle_Internal_set_Void_ITextHandle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextElement>.NativeClassPtr, 100664484);
			TextElement.NativeMethodInfoPtr_HandleEvent_Public_Virtual_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextElement>.NativeClassPtr, 100664485);
			TextElement.NativeMethodInfoPtr_OnGeometryChanged_Private_Void_GeometryChangedEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextElement>.NativeClassPtr, 100664486);
			TextElement.NativeMethodInfoPtr_get_text_Public_Virtual_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextElement>.NativeClassPtr, 100664487);
			TextElement.NativeMethodInfoPtr_set_text_Public_Virtual_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextElement>.NativeClassPtr, 100664488);
			TextElement.NativeMethodInfoPtr_get_enableRichText_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextElement>.NativeClassPtr, 100664489);
			TextElement.NativeMethodInfoPtr_set_enableRichText_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextElement>.NativeClassPtr, 100664490);
			TextElement.NativeMethodInfoPtr_get_displayTooltipWhenElided_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextElement>.NativeClassPtr, 100664491);
			TextElement.NativeMethodInfoPtr_set_displayTooltipWhenElided_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextElement>.NativeClassPtr, 100664492);
			TextElement.NativeMethodInfoPtr_get_isElided_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextElement>.NativeClassPtr, 100664493);
			TextElement.NativeMethodInfoPtr_set_isElided_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextElement>.NativeClassPtr, 100664494);
			TextElement.NativeMethodInfoPtr_OnGenerateVisualContent_Private_Void_MeshGenerationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextElement>.NativeClassPtr, 100664495);
			TextElement.NativeMethodInfoPtr_ElideText_Internal_String_String_String_Single_TextOverflowPosition_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextElement>.NativeClassPtr, 100664496);
			TextElement.NativeMethodInfoPtr_UpdateTooltip_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextElement>.NativeClassPtr, 100664497);
			TextElement.NativeMethodInfoPtr_UpdateVisibleText_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextElement>.NativeClassPtr, 100664498);
			TextElement.NativeMethodInfoPtr_ShouldElide_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextElement>.NativeClassPtr, 100664499);
			TextElement.NativeMethodInfoPtr_TextLibraryCanElide_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextElement>.NativeClassPtr, 100664500);
			TextElement.NativeMethodInfoPtr_MeasureTextSize_Public_Vector2_String_Single_MeasureMode_Single_MeasureMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextElement>.NativeClassPtr, 100664501);
			TextElement.NativeMethodInfoPtr_DoMeasure_FamOrAssem_Virtual_Vector2_Single_MeasureMode_Single_MeasureMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextElement>.NativeClassPtr, 100664502);
			TextElement.NativeMethodInfoPtr_UnityEngine_UIElements_INotifyValueChanged_System_String__get_value_Private_Virtual_Final_New_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextElement>.NativeClassPtr, 100664503);
			TextElement.NativeMethodInfoPtr_UnityEngine_UIElements_INotifyValueChanged_System_String__set_value_Private_Virtual_Final_New_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextElement>.NativeClassPtr, 100664504);
			TextElement.NativeMethodInfoPtr_UnityEngine_UIElements_INotifyValueChanged_System_String__SetValueWithoutNotify_Private_Virtual_Final_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextElement>.NativeClassPtr, 100664505);
		}

		// Token: 0x06000979 RID: 2425 RVA: 0x00030CEC File Offset: 0x0002EEEC
		public TextElement(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x0600097A RID: 2426 RVA: 0x00031D9C File Offset: 0x0002FF9C
		// (set) Token: 0x0600097B RID: 2427 RVA: 0x00031DBC File Offset: 0x0002FFBC
		public unsafe static string ussClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextElement.NativeFieldInfoPtr_ussClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextElement.NativeFieldInfoPtr_ussClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x0600097C RID: 2428 RVA: 0x00031DD4 File Offset: 0x0002FFD4
		// (set) Token: 0x0600097D RID: 2429 RVA: 0x00031E08 File Offset: 0x00030008
		public unsafe ITextHandle m_TextHandle
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElement.NativeFieldInfoPtr_m_TextHandle);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ITextHandle>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElement.NativeFieldInfoPtr_m_TextHandle), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x0600097E RID: 2430 RVA: 0x00031E30 File Offset: 0x00030030
		// (set) Token: 0x0600097F RID: 2431 RVA: 0x00031E4E File Offset: 0x0003004E
		public unsafe static int maxTextVertices
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(TextElement.NativeFieldInfoPtr_maxTextVertices, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextElement.NativeFieldInfoPtr_maxTextVertices, (void*)(&value));
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000980 RID: 2432 RVA: 0x00031E60 File Offset: 0x00030060
		// (set) Token: 0x06000981 RID: 2433 RVA: 0x00031E89 File Offset: 0x00030089
		public unsafe string m_Text
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElement.NativeFieldInfoPtr_m_Text);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElement.NativeFieldInfoPtr_m_Text), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000982 RID: 2434 RVA: 0x00031EB0 File Offset: 0x000300B0
		// (set) Token: 0x06000983 RID: 2435 RVA: 0x00031ED8 File Offset: 0x000300D8
		public unsafe bool m_EnableRichText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElement.NativeFieldInfoPtr_m_EnableRichText);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElement.NativeFieldInfoPtr_m_EnableRichText)) = value;
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000984 RID: 2436 RVA: 0x00031EFC File Offset: 0x000300FC
		// (set) Token: 0x06000985 RID: 2437 RVA: 0x00031F24 File Offset: 0x00030124
		public unsafe bool m_DisplayTooltipWhenElided
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElement.NativeFieldInfoPtr_m_DisplayTooltipWhenElided);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElement.NativeFieldInfoPtr_m_DisplayTooltipWhenElided)) = value;
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000986 RID: 2438 RVA: 0x00031F48 File Offset: 0x00030148
		// (set) Token: 0x06000987 RID: 2439 RVA: 0x00031F70 File Offset: 0x00030170
		public new unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElement.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElement.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000988 RID: 2440 RVA: 0x00031F94 File Offset: 0x00030194
		// (set) Token: 0x06000989 RID: 2441 RVA: 0x00031FB4 File Offset: 0x000301B4
		public unsafe static string k_EllipsisText
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(TextElement.NativeFieldInfoPtr_k_EllipsisText, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(TextElement.NativeFieldInfoPtr_k_EllipsisText, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x0600098A RID: 2442 RVA: 0x00031FCC File Offset: 0x000301CC
		// (set) Token: 0x0600098B RID: 2443 RVA: 0x00031FF4 File Offset: 0x000301F4
		public unsafe bool m_WasElided
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElement.NativeFieldInfoPtr_m_WasElided);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElement.NativeFieldInfoPtr_m_WasElided)) = value;
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x0600098C RID: 2444 RVA: 0x00032018 File Offset: 0x00030218
		// (set) Token: 0x0600098D RID: 2445 RVA: 0x00032040 File Offset: 0x00030240
		public unsafe bool m_UpdateTextParams
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElement.NativeFieldInfoPtr_m_UpdateTextParams);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElement.NativeFieldInfoPtr_m_UpdateTextParams)) = value;
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x0600098E RID: 2446 RVA: 0x00032064 File Offset: 0x00030264
		// (set) Token: 0x0600098F RID: 2447 RVA: 0x00032096 File Offset: 0x00030296
		public MeshGenerationContextUtils.TextParams m_TextParams
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElement.NativeFieldInfoPtr_m_TextParams);
				return new MeshGenerationContextUtils.TextParams(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<MeshGenerationContextUtils.TextParams>.NativeClassPtr, intPtr));
			}
			set
			{
				cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElement.NativeFieldInfoPtr_m_TextParams), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<MeshGenerationContextUtils.TextParams>.NativeClassPtr, (UIntPtr)0));
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000990 RID: 2448 RVA: 0x000320CC File Offset: 0x000302CC
		// (set) Token: 0x06000991 RID: 2449 RVA: 0x000320F4 File Offset: 0x000302F4
		public unsafe int m_PreviousTextParamsHashCode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElement.NativeFieldInfoPtr_m_PreviousTextParamsHashCode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElement.NativeFieldInfoPtr_m_PreviousTextParamsHashCode)) = value;
			}
		}

		// Token: 0x06000992 RID: 2450 RVA: 0x00032118 File Offset: 0x00030318
		public int VerticesCount(string text)
		{
			MeshGenerationContextUtils.TextParams textParams = this.m_TextParams;
			textParams.text = text;
			return this.textHandle.VerticesCount(textParams, base.scaledPixelsPerPoint);
		}

		// Token: 0x040006DB RID: 1755
		private static readonly IntPtr NativeFieldInfoPtr_ussClassName;

		// Token: 0x040006DC RID: 1756
		private static readonly IntPtr NativeFieldInfoPtr_m_TextHandle;

		// Token: 0x040006DD RID: 1757
		private static readonly IntPtr NativeFieldInfoPtr_maxTextVertices;

		// Token: 0x040006DE RID: 1758
		private static readonly IntPtr NativeFieldInfoPtr_m_Text;

		// Token: 0x040006DF RID: 1759
		private static readonly IntPtr NativeFieldInfoPtr_m_EnableRichText;

		// Token: 0x040006E0 RID: 1760
		private static readonly IntPtr NativeFieldInfoPtr_m_DisplayTooltipWhenElided;

		// Token: 0x040006E1 RID: 1761
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x040006E2 RID: 1762
		private static readonly IntPtr NativeFieldInfoPtr_k_EllipsisText;

		// Token: 0x040006E3 RID: 1763
		private static readonly IntPtr NativeFieldInfoPtr_m_WasElided;

		// Token: 0x040006E4 RID: 1764
		private static readonly IntPtr NativeFieldInfoPtr_m_UpdateTextParams;

		// Token: 0x040006E5 RID: 1765
		private static readonly IntPtr NativeFieldInfoPtr_m_TextParams;

		// Token: 0x040006E6 RID: 1766
		private static readonly IntPtr NativeFieldInfoPtr_m_PreviousTextParamsHashCode;

		// Token: 0x040006E7 RID: 1767
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040006E8 RID: 1768
		private static readonly IntPtr NativeMethodInfoPtr_get_textHandle_Internal_get_ITextHandle_0;

		// Token: 0x040006E9 RID: 1769
		private static readonly IntPtr NativeMethodInfoPtr_set_textHandle_Internal_set_Void_ITextHandle_0;

		// Token: 0x040006EA RID: 1770
		private static readonly IntPtr NativeMethodInfoPtr_HandleEvent_Public_Virtual_Void_EventBase_0;

		// Token: 0x040006EB RID: 1771
		private static readonly IntPtr NativeMethodInfoPtr_OnGeometryChanged_Private_Void_GeometryChangedEvent_0;

		// Token: 0x040006EC RID: 1772
		private static readonly IntPtr NativeMethodInfoPtr_get_text_Public_Virtual_New_get_String_0;

		// Token: 0x040006ED RID: 1773
		private static readonly IntPtr NativeMethodInfoPtr_set_text_Public_Virtual_New_set_Void_String_0;

		// Token: 0x040006EE RID: 1774
		private static readonly IntPtr NativeMethodInfoPtr_get_enableRichText_Public_get_Boolean_0;

		// Token: 0x040006EF RID: 1775
		private static readonly IntPtr NativeMethodInfoPtr_set_enableRichText_Public_set_Void_Boolean_0;

		// Token: 0x040006F0 RID: 1776
		private static readonly IntPtr NativeMethodInfoPtr_get_displayTooltipWhenElided_Public_get_Boolean_0;

		// Token: 0x040006F1 RID: 1777
		private static readonly IntPtr NativeMethodInfoPtr_set_displayTooltipWhenElided_Public_set_Void_Boolean_0;

		// Token: 0x040006F2 RID: 1778
		private static readonly IntPtr NativeMethodInfoPtr_get_isElided_Public_get_Boolean_0;

		// Token: 0x040006F3 RID: 1779
		private static readonly IntPtr NativeMethodInfoPtr_set_isElided_Private_set_Void_Boolean_0;

		// Token: 0x040006F4 RID: 1780
		private static readonly IntPtr NativeMethodInfoPtr_OnGenerateVisualContent_Private_Void_MeshGenerationContext_0;

		// Token: 0x040006F5 RID: 1781
		private static readonly IntPtr NativeMethodInfoPtr_ElideText_Internal_String_String_String_Single_TextOverflowPosition_0;

		// Token: 0x040006F6 RID: 1782
		private static readonly IntPtr NativeMethodInfoPtr_UpdateTooltip_Private_Void_0;

		// Token: 0x040006F7 RID: 1783
		private static readonly IntPtr NativeMethodInfoPtr_UpdateVisibleText_Private_Void_0;

		// Token: 0x040006F8 RID: 1784
		private static readonly IntPtr NativeMethodInfoPtr_ShouldElide_Private_Boolean_0;

		// Token: 0x040006F9 RID: 1785
		private static readonly IntPtr NativeMethodInfoPtr_TextLibraryCanElide_Private_Boolean_0;

		// Token: 0x040006FA RID: 1786
		private static readonly IntPtr NativeMethodInfoPtr_MeasureTextSize_Public_Vector2_String_Single_MeasureMode_Single_MeasureMode_0;

		// Token: 0x040006FB RID: 1787
		private static readonly IntPtr NativeMethodInfoPtr_DoMeasure_FamOrAssem_Virtual_Vector2_Single_MeasureMode_Single_MeasureMode_0;

		// Token: 0x040006FC RID: 1788
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_INotifyValueChanged_System_String__get_value_Private_Virtual_Final_New_get_String_0;

		// Token: 0x040006FD RID: 1789
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_INotifyValueChanged_System_String__set_value_Private_Virtual_Final_New_set_Void_String_0;

		// Token: 0x040006FE RID: 1790
		private static readonly IntPtr NativeMethodInfoPtr_UnityEngine_UIElements_INotifyValueChanged_System_String__SetValueWithoutNotify_Private_Virtual_Final_New_Void_String_0;

		// Token: 0x020000BD RID: 189
		public new class UxmlFactory : UxmlFactory<TextElement, TextElement.UxmlTraits>
		{
			// Token: 0x06000993 RID: 2451 RVA: 0x0003214C File Offset: 0x0003034C
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 631622, RefRangeEnd = 631623, XrefRangeStart = 631619, XrefRangeEnd = 631622, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlFactory()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextElement.UxmlFactory>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextElement.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000994 RID: 2452 RVA: 0x00032197 File Offset: 0x00030397
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlFactory()
			{
				Il2CppClassPointerStore<TextElement.UxmlFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TextElement>.NativeClassPtr, "UxmlFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextElement.UxmlFactory>.NativeClassPtr);
				TextElement.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextElement.UxmlFactory>.NativeClassPtr, 100664507);
			}

			// Token: 0x06000995 RID: 2453 RVA: 0x000321CB File Offset: 0x000303CB
			public UxmlFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040006FF RID: 1791
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000BE RID: 190
		public new class UxmlTraits : BindableElement.UxmlTraits
		{
			// Token: 0x06000996 RID: 2454 RVA: 0x000321D4 File Offset: 0x000303D4
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 631629, RefRangeEnd = 631630, XrefRangeStart = 631623, XrefRangeEnd = 631629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(bag);
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cc));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), TextElement.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000997 RID: 2455 RVA: 0x00032270 File Offset: 0x00030470
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 631656, RefRangeEnd = 631660, XrefRangeStart = 631630, XrefRangeEnd = 631656, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlTraits()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<TextElement.UxmlTraits>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(TextElement.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000998 RID: 2456 RVA: 0x000322BC File Offset: 0x000304BC
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlTraits()
			{
				Il2CppClassPointerStore<TextElement.UxmlTraits>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<TextElement>.NativeClassPtr, "UxmlTraits");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<TextElement.UxmlTraits>.NativeClassPtr);
				TextElement.UxmlTraits.NativeFieldInfoPtr_m_Text = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElement.UxmlTraits>.NativeClassPtr, "m_Text");
				TextElement.UxmlTraits.NativeFieldInfoPtr_m_EnableRichText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElement.UxmlTraits>.NativeClassPtr, "m_EnableRichText");
				TextElement.UxmlTraits.NativeFieldInfoPtr_m_DisplayTooltipWhenElided = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<TextElement.UxmlTraits>.NativeClassPtr, "m_DisplayTooltipWhenElided");
				TextElement.UxmlTraits.NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextElement.UxmlTraits>.NativeClassPtr, 100664508);
				TextElement.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<TextElement.UxmlTraits>.NativeClassPtr, 100664509);
			}

			// Token: 0x06000999 RID: 2457 RVA: 0x000310C3 File Offset: 0x0002F2C3
			public UxmlTraits(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170002EA RID: 746
			// (get) Token: 0x0600099A RID: 2458 RVA: 0x0003234C File Offset: 0x0003054C
			// (set) Token: 0x0600099B RID: 2459 RVA: 0x00032380 File Offset: 0x00030580
			public unsafe UxmlStringAttributeDescription m_Text
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElement.UxmlTraits.NativeFieldInfoPtr_m_Text);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlStringAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElement.UxmlTraits.NativeFieldInfoPtr_m_Text), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002EB RID: 747
			// (get) Token: 0x0600099C RID: 2460 RVA: 0x000323A8 File Offset: 0x000305A8
			// (set) Token: 0x0600099D RID: 2461 RVA: 0x000323DC File Offset: 0x000305DC
			public unsafe UxmlBoolAttributeDescription m_EnableRichText
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElement.UxmlTraits.NativeFieldInfoPtr_m_EnableRichText);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlBoolAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElement.UxmlTraits.NativeFieldInfoPtr_m_EnableRichText), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x170002EC RID: 748
			// (get) Token: 0x0600099E RID: 2462 RVA: 0x00032404 File Offset: 0x00030604
			// (set) Token: 0x0600099F RID: 2463 RVA: 0x00032438 File Offset: 0x00030638
			public unsafe UxmlBoolAttributeDescription m_DisplayTooltipWhenElided
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElement.UxmlTraits.NativeFieldInfoPtr_m_DisplayTooltipWhenElided);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<UxmlBoolAttributeDescription>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(TextElement.UxmlTraits.NativeFieldInfoPtr_m_DisplayTooltipWhenElided), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000700 RID: 1792
			private static readonly IntPtr NativeFieldInfoPtr_m_Text;

			// Token: 0x04000701 RID: 1793
			private static readonly IntPtr NativeFieldInfoPtr_m_EnableRichText;

			// Token: 0x04000702 RID: 1794
			private static readonly IntPtr NativeFieldInfoPtr_m_DisplayTooltipWhenElided;

			// Token: 0x04000703 RID: 1795
			private static readonly IntPtr NativeMethodInfoPtr_Init_Public_Virtual_Void_VisualElement_IUxmlAttributes_CreationContext_0;

			// Token: 0x04000704 RID: 1796
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x020000BF RID: 191
			public sealed class <get_uxmlChildElementsDescription>d__4
			{
			}
		}
	}
}
