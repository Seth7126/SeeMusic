using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000152 RID: 338
	public class KeyboardTextEditorEventHandler : TextEditorEventHandler
	{
		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x0600115D RID: 4445 RVA: 0x00055BA0 File Offset: 0x00053DA0
		// (set) Token: 0x0600115E RID: 4446 RVA: 0x00055BF0 File Offset: 0x00053DF0
		public unsafe bool isClicking
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardTextEditorEventHandler.NativeMethodInfoPtr_get_isClicking_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640760, XrefRangeEnd = 640762, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardTextEditorEventHandler.NativeMethodInfoPtr_set_isClicking_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600115F RID: 4447 RVA: 0x00055C44 File Offset: 0x00053E44
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 640769, RefRangeEnd = 640770, XrefRangeStart = 640762, XrefRangeEnd = 640769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe KeyboardTextEditorEventHandler(TextEditorEngine editorEngine, ITextInputField textInputField)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<KeyboardTextEditorEventHandler>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(editorEngine);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(textInputField);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardTextEditorEventHandler.NativeMethodInfoPtr__ctor_Public_Void_TextEditorEngine_ITextInputField_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001160 RID: 4448 RVA: 0x00055CC0 File Offset: 0x00053EC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640770, XrefRangeEnd = 640830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ExecuteDefaultActionAtTarget(EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), KeyboardTextEditorEventHandler.NativeMethodInfoPtr_ExecuteDefaultActionAtTarget_Public_Virtual_Void_EventBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001161 RID: 4449 RVA: 0x00055D24 File Offset: 0x00053F24
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640830, XrefRangeEnd = 640846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnFocus(FocusEvent _)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardTextEditorEventHandler.NativeMethodInfoPtr_OnFocus_Private_Void_FocusEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001162 RID: 4450 RVA: 0x00055D80 File Offset: 0x00053F80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640846, XrefRangeEnd = 640847, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnBlur(BlurEvent _)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardTextEditorEventHandler.NativeMethodInfoPtr_OnBlur_Private_Void_BlurEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001163 RID: 4451 RVA: 0x00055DDC File Offset: 0x00053FDC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640847, XrefRangeEnd = 640885, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnMouseDown(MouseDownEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardTextEditorEventHandler.NativeMethodInfoPtr_OnMouseDown_Private_Void_MouseDownEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001164 RID: 4452 RVA: 0x00055E38 File Offset: 0x00054038
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640885, XrefRangeEnd = 640896, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnMouseUp(MouseUpEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardTextEditorEventHandler.NativeMethodInfoPtr_OnMouseUp_Private_Void_MouseUpEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001165 RID: 4453 RVA: 0x00055E94 File Offset: 0x00054094
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640896, XrefRangeEnd = 640919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnMouseMove(MouseMoveEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardTextEditorEventHandler.NativeMethodInfoPtr_OnMouseMove_Private_Void_MouseMoveEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001166 RID: 4454 RVA: 0x00055EF0 File Offset: 0x000540F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640919, XrefRangeEnd = 640925, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessDragMove(MouseMoveEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardTextEditorEventHandler.NativeMethodInfoPtr_ProcessDragMove_Private_Void_MouseMoveEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001167 RID: 4455 RVA: 0x00055F4C File Offset: 0x0005414C
		[CallerCount(0)]
		public unsafe bool MoveDistanceQualifiesForDrag(Vector2 start, Vector2 current)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref start;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref current;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardTextEditorEventHandler.NativeMethodInfoPtr_MoveDistanceQualifiesForDrag_Private_Boolean_Vector2_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001168 RID: 4456 RVA: 0x00055FC4 File Offset: 0x000541C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640925, XrefRangeEnd = 640943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnKeyDown(KeyDownEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardTextEditorEventHandler.NativeMethodInfoPtr_OnKeyDown_Private_Void_KeyDownEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001169 RID: 4457 RVA: 0x00056020 File Offset: 0x00054220
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 640943, XrefRangeEnd = 640962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnValidateCommandEvent(ValidateCommandEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardTextEditorEventHandler.NativeMethodInfoPtr_OnValidateCommandEvent_Private_Void_ValidateCommandEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600116A RID: 4458 RVA: 0x0005607C File Offset: 0x0005427C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 640991, RefRangeEnd = 640992, XrefRangeStart = 640962, XrefRangeEnd = 640991, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnExecuteCommandEvent(ExecuteCommandEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardTextEditorEventHandler.NativeMethodInfoPtr_OnExecuteCommandEvent_Private_Void_ExecuteCommandEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600116B RID: 4459 RVA: 0x000560D8 File Offset: 0x000542D8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 641025, RefRangeEnd = 641026, XrefRangeStart = 640992, XrefRangeEnd = 641025, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PreDrawCursor(string newText)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(newText);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardTextEditorEventHandler.NativeMethodInfoPtr_PreDrawCursor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600116C RID: 4460 RVA: 0x00056134 File Offset: 0x00054334
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 641028, RefRangeEnd = 641029, XrefRangeStart = 641026, XrefRangeEnd = 641028, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PostDrawCursor()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(KeyboardTextEditorEventHandler.NativeMethodInfoPtr_PostDrawCursor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600116D RID: 4461 RVA: 0x00056178 File Offset: 0x00054378
		// Note: this type is marked as 'beforefieldinit'.
		static KeyboardTextEditorEventHandler()
		{
			Il2CppClassPointerStore<KeyboardTextEditorEventHandler>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "KeyboardTextEditorEventHandler");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<KeyboardTextEditorEventHandler>.NativeClassPtr);
			KeyboardTextEditorEventHandler.NativeFieldInfoPtr_m_Changed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardTextEditorEventHandler>.NativeClassPtr, "m_Changed");
			KeyboardTextEditorEventHandler.NativeFieldInfoPtr_m_Dragged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardTextEditorEventHandler>.NativeClassPtr, "m_Dragged");
			KeyboardTextEditorEventHandler.NativeFieldInfoPtr_m_DragToPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardTextEditorEventHandler>.NativeClassPtr, "m_DragToPosition");
			KeyboardTextEditorEventHandler.NativeFieldInfoPtr_m_SelectAllOnMouseUp = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardTextEditorEventHandler>.NativeClassPtr, "m_SelectAllOnMouseUp");
			KeyboardTextEditorEventHandler.NativeFieldInfoPtr_m_PreDrawCursorText = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardTextEditorEventHandler>.NativeClassPtr, "m_PreDrawCursorText");
			KeyboardTextEditorEventHandler.NativeFieldInfoPtr_m_IsClicking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardTextEditorEventHandler>.NativeClassPtr, "m_IsClicking");
			KeyboardTextEditorEventHandler.NativeFieldInfoPtr_m_ClickStartPosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardTextEditorEventHandler>.NativeClassPtr, "m_ClickStartPosition");
			KeyboardTextEditorEventHandler.NativeFieldInfoPtr_m_ImguiEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<KeyboardTextEditorEventHandler>.NativeClassPtr, "m_ImguiEvent");
			KeyboardTextEditorEventHandler.NativeMethodInfoPtr_get_isClicking_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardTextEditorEventHandler>.NativeClassPtr, 100665373);
			KeyboardTextEditorEventHandler.NativeMethodInfoPtr_set_isClicking_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardTextEditorEventHandler>.NativeClassPtr, 100665374);
			KeyboardTextEditorEventHandler.NativeMethodInfoPtr__ctor_Public_Void_TextEditorEngine_ITextInputField_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardTextEditorEventHandler>.NativeClassPtr, 100665375);
			KeyboardTextEditorEventHandler.NativeMethodInfoPtr_ExecuteDefaultActionAtTarget_Public_Virtual_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardTextEditorEventHandler>.NativeClassPtr, 100665376);
			KeyboardTextEditorEventHandler.NativeMethodInfoPtr_OnFocus_Private_Void_FocusEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardTextEditorEventHandler>.NativeClassPtr, 100665377);
			KeyboardTextEditorEventHandler.NativeMethodInfoPtr_OnBlur_Private_Void_BlurEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardTextEditorEventHandler>.NativeClassPtr, 100665378);
			KeyboardTextEditorEventHandler.NativeMethodInfoPtr_OnMouseDown_Private_Void_MouseDownEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardTextEditorEventHandler>.NativeClassPtr, 100665379);
			KeyboardTextEditorEventHandler.NativeMethodInfoPtr_OnMouseUp_Private_Void_MouseUpEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardTextEditorEventHandler>.NativeClassPtr, 100665380);
			KeyboardTextEditorEventHandler.NativeMethodInfoPtr_OnMouseMove_Private_Void_MouseMoveEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardTextEditorEventHandler>.NativeClassPtr, 100665381);
			KeyboardTextEditorEventHandler.NativeMethodInfoPtr_ProcessDragMove_Private_Void_MouseMoveEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardTextEditorEventHandler>.NativeClassPtr, 100665382);
			KeyboardTextEditorEventHandler.NativeMethodInfoPtr_MoveDistanceQualifiesForDrag_Private_Boolean_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardTextEditorEventHandler>.NativeClassPtr, 100665383);
			KeyboardTextEditorEventHandler.NativeMethodInfoPtr_OnKeyDown_Private_Void_KeyDownEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardTextEditorEventHandler>.NativeClassPtr, 100665384);
			KeyboardTextEditorEventHandler.NativeMethodInfoPtr_OnValidateCommandEvent_Private_Void_ValidateCommandEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardTextEditorEventHandler>.NativeClassPtr, 100665385);
			KeyboardTextEditorEventHandler.NativeMethodInfoPtr_OnExecuteCommandEvent_Private_Void_ExecuteCommandEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardTextEditorEventHandler>.NativeClassPtr, 100665386);
			KeyboardTextEditorEventHandler.NativeMethodInfoPtr_PreDrawCursor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardTextEditorEventHandler>.NativeClassPtr, 100665387);
			KeyboardTextEditorEventHandler.NativeMethodInfoPtr_PostDrawCursor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<KeyboardTextEditorEventHandler>.NativeClassPtr, 100665388);
		}

		// Token: 0x0600116E RID: 4462 RVA: 0x00056388 File Offset: 0x00054588
		public KeyboardTextEditorEventHandler(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x0600116F RID: 4463 RVA: 0x00056394 File Offset: 0x00054594
		// (set) Token: 0x06001170 RID: 4464 RVA: 0x000563BC File Offset: 0x000545BC
		public unsafe bool m_Changed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardTextEditorEventHandler.NativeFieldInfoPtr_m_Changed);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardTextEditorEventHandler.NativeFieldInfoPtr_m_Changed)) = value;
			}
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x06001171 RID: 4465 RVA: 0x000563E0 File Offset: 0x000545E0
		// (set) Token: 0x06001172 RID: 4466 RVA: 0x00056408 File Offset: 0x00054608
		public unsafe bool m_Dragged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardTextEditorEventHandler.NativeFieldInfoPtr_m_Dragged);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardTextEditorEventHandler.NativeFieldInfoPtr_m_Dragged)) = value;
			}
		}

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06001173 RID: 4467 RVA: 0x0005642C File Offset: 0x0005462C
		// (set) Token: 0x06001174 RID: 4468 RVA: 0x00056454 File Offset: 0x00054654
		public unsafe bool m_DragToPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardTextEditorEventHandler.NativeFieldInfoPtr_m_DragToPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardTextEditorEventHandler.NativeFieldInfoPtr_m_DragToPosition)) = value;
			}
		}

		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x06001175 RID: 4469 RVA: 0x00056478 File Offset: 0x00054678
		// (set) Token: 0x06001176 RID: 4470 RVA: 0x000564A0 File Offset: 0x000546A0
		public unsafe bool m_SelectAllOnMouseUp
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardTextEditorEventHandler.NativeFieldInfoPtr_m_SelectAllOnMouseUp);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardTextEditorEventHandler.NativeFieldInfoPtr_m_SelectAllOnMouseUp)) = value;
			}
		}

		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x06001177 RID: 4471 RVA: 0x000564C4 File Offset: 0x000546C4
		// (set) Token: 0x06001178 RID: 4472 RVA: 0x000564ED File Offset: 0x000546ED
		public unsafe string m_PreDrawCursorText
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardTextEditorEventHandler.NativeFieldInfoPtr_m_PreDrawCursorText);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardTextEditorEventHandler.NativeFieldInfoPtr_m_PreDrawCursorText), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x06001179 RID: 4473 RVA: 0x00056514 File Offset: 0x00054714
		// (set) Token: 0x0600117A RID: 4474 RVA: 0x0005653C File Offset: 0x0005473C
		public unsafe bool m_IsClicking
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardTextEditorEventHandler.NativeFieldInfoPtr_m_IsClicking);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardTextEditorEventHandler.NativeFieldInfoPtr_m_IsClicking)) = value;
			}
		}

		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x0600117B RID: 4475 RVA: 0x00056560 File Offset: 0x00054760
		// (set) Token: 0x0600117C RID: 4476 RVA: 0x00056588 File Offset: 0x00054788
		public unsafe Vector2 m_ClickStartPosition
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardTextEditorEventHandler.NativeFieldInfoPtr_m_ClickStartPosition);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardTextEditorEventHandler.NativeFieldInfoPtr_m_ClickStartPosition)) = value;
			}
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x0600117D RID: 4477 RVA: 0x000565AC File Offset: 0x000547AC
		// (set) Token: 0x0600117E RID: 4478 RVA: 0x000565E0 File Offset: 0x000547E0
		public unsafe Event m_ImguiEvent
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardTextEditorEventHandler.NativeFieldInfoPtr_m_ImguiEvent);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Event>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(KeyboardTextEditorEventHandler.NativeFieldInfoPtr_m_ImguiEvent), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000C48 RID: 3144
		private static readonly IntPtr NativeFieldInfoPtr_m_Changed;

		// Token: 0x04000C49 RID: 3145
		private static readonly IntPtr NativeFieldInfoPtr_m_Dragged;

		// Token: 0x04000C4A RID: 3146
		private static readonly IntPtr NativeFieldInfoPtr_m_DragToPosition;

		// Token: 0x04000C4B RID: 3147
		private static readonly IntPtr NativeFieldInfoPtr_m_SelectAllOnMouseUp;

		// Token: 0x04000C4C RID: 3148
		private static readonly IntPtr NativeFieldInfoPtr_m_PreDrawCursorText;

		// Token: 0x04000C4D RID: 3149
		private static readonly IntPtr NativeFieldInfoPtr_m_IsClicking;

		// Token: 0x04000C4E RID: 3150
		private static readonly IntPtr NativeFieldInfoPtr_m_ClickStartPosition;

		// Token: 0x04000C4F RID: 3151
		private static readonly IntPtr NativeFieldInfoPtr_m_ImguiEvent;

		// Token: 0x04000C50 RID: 3152
		private static readonly IntPtr NativeMethodInfoPtr_get_isClicking_Private_get_Boolean_0;

		// Token: 0x04000C51 RID: 3153
		private static readonly IntPtr NativeMethodInfoPtr_set_isClicking_Private_set_Void_Boolean_0;

		// Token: 0x04000C52 RID: 3154
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_TextEditorEngine_ITextInputField_0;

		// Token: 0x04000C53 RID: 3155
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteDefaultActionAtTarget_Public_Virtual_Void_EventBase_0;

		// Token: 0x04000C54 RID: 3156
		private static readonly IntPtr NativeMethodInfoPtr_OnFocus_Private_Void_FocusEvent_0;

		// Token: 0x04000C55 RID: 3157
		private static readonly IntPtr NativeMethodInfoPtr_OnBlur_Private_Void_BlurEvent_0;

		// Token: 0x04000C56 RID: 3158
		private static readonly IntPtr NativeMethodInfoPtr_OnMouseDown_Private_Void_MouseDownEvent_0;

		// Token: 0x04000C57 RID: 3159
		private static readonly IntPtr NativeMethodInfoPtr_OnMouseUp_Private_Void_MouseUpEvent_0;

		// Token: 0x04000C58 RID: 3160
		private static readonly IntPtr NativeMethodInfoPtr_OnMouseMove_Private_Void_MouseMoveEvent_0;

		// Token: 0x04000C59 RID: 3161
		private static readonly IntPtr NativeMethodInfoPtr_ProcessDragMove_Private_Void_MouseMoveEvent_0;

		// Token: 0x04000C5A RID: 3162
		private static readonly IntPtr NativeMethodInfoPtr_MoveDistanceQualifiesForDrag_Private_Boolean_Vector2_Vector2_0;

		// Token: 0x04000C5B RID: 3163
		private static readonly IntPtr NativeMethodInfoPtr_OnKeyDown_Private_Void_KeyDownEvent_0;

		// Token: 0x04000C5C RID: 3164
		private static readonly IntPtr NativeMethodInfoPtr_OnValidateCommandEvent_Private_Void_ValidateCommandEvent_0;

		// Token: 0x04000C5D RID: 3165
		private static readonly IntPtr NativeMethodInfoPtr_OnExecuteCommandEvent_Private_Void_ExecuteCommandEvent_0;

		// Token: 0x04000C5E RID: 3166
		private static readonly IntPtr NativeMethodInfoPtr_PreDrawCursor_Public_Void_String_0;

		// Token: 0x04000C5F RID: 3167
		private static readonly IntPtr NativeMethodInfoPtr_PostDrawCursor_Public_Void_0;
	}
}
