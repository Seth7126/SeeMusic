using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace UnityEngine.UIElements
{
	// Token: 0x02000016 RID: 22
	public class DefaultEventSystem : Object
	{
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00006C64 File Offset: 0x00004E64
		public unsafe bool isAppFocused
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 621353, XrefRangeEnd = 621354, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.NativeMethodInfoPtr_get_isAppFocused_Private_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00006CB4 File Offset: 0x00004EB4
		// (set) Token: 0x06000134 RID: 308 RVA: 0x00007A9D File Offset: 0x00005C9D
		public unsafe DefaultEventSystem.IInput input
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 621356, RefRangeEnd = 621357, XrefRangeStart = 621354, XrefRangeEnd = 621356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.NativeMethodInfoPtr_get_input_Internal_get_IInput_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<DefaultEventSystem.IInput>(intPtr3) : null;
			}
			set
			{
				this.m_Input = value;
			}
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00006D0C File Offset: 0x00004F0C
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 621372, RefRangeEnd = 621382, XrefRangeStart = 621357, XrefRangeEnd = 621372, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DefaultEventSystem.IInput GetDefaultInput()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.NativeMethodInfoPtr_GetDefaultInput_Private_IInput_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<DefaultEventSystem.IInput>(intPtr3) : null;
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00006D64 File Offset: 0x00004F64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 621382, XrefRangeEnd = 621383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ShouldIgnoreEventsOnAppNotFocused()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.NativeMethodInfoPtr_ShouldIgnoreEventsOnAppNotFocused_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00006DB4 File Offset: 0x00004FB4
		// (set) Token: 0x06000109 RID: 265 RVA: 0x00006E0C File Offset: 0x0000500C
		public unsafe BaseRuntimePanel focusedPanel
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.NativeMethodInfoPtr_get_focusedPanel_Public_get_BaseRuntimePanel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<BaseRuntimePanel>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 621389, RefRangeEnd = 621391, XrefRangeStart = 621383, XrefRangeEnd = 621389, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.NativeMethodInfoPtr_set_focusedPanel_Public_set_Void_BaseRuntimePanel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00006E68 File Offset: 0x00005068
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 621396, RefRangeEnd = 621397, XrefRangeStart = 621391, XrefRangeEnd = 621396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update(DefaultEventSystem.UpdateMode updateMode = DefaultEventSystem.UpdateMode.Always)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref updateMode;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.NativeMethodInfoPtr_Update_Public_Void_UpdateMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600010B RID: 267 RVA: 0x00006EBC File Offset: 0x000050BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 621473, RefRangeEnd = 621474, XrefRangeStart = 621397, XrefRangeEnd = 621473, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendIMGUIEvents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.NativeMethodInfoPtr_SendIMGUIEvents_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600010C RID: 268 RVA: 0x00006F00 File Offset: 0x00005100
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 621532, RefRangeEnd = 621533, XrefRangeStart = 621474, XrefRangeEnd = 621532, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendInputEvents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.NativeMethodInfoPtr_SendInputEvents_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600010D RID: 269 RVA: 0x00006F44 File Offset: 0x00005144
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 621562, RefRangeEnd = 621566, XrefRangeStart = 621533, XrefRangeEnd = 621562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendFocusBasedEvent<TArg>(Func<TArg, EventBase> evtFactory, TArg arg)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evtFactory);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(TArg).IsValueType)
			{
				TArg targ = arg;
				intPtr = ((targ is string) ? IL2CPP.ManagedStringToIl2Cpp(targ as string) : IL2CPP.Il2CppObjectBaseToPtr(targ as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref arg;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.MethodInfoStoreGeneric_SendFocusBasedEvent_Internal_Void_Func_2_TArg_EventBase_TArg_0<TArg>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x0600010E RID: 270 RVA: 0x00006FF4 File Offset: 0x000051F4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 621620, RefRangeEnd = 621622, XrefRangeStart = 621566, XrefRangeEnd = 621620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendPositionBasedEvent<TArg>(Vector3 mousePosition, Vector3 delta, int pointerId, Nullable<int> targetDisplay, Func<Vector3, Vector3, TArg, EventBase> evtFactory, TArg arg, bool deselectIfNoTarget = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref mousePosition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref delta;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointerId;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(targetDisplay);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(evtFactory);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(TArg).IsValueType)
			{
				TArg targ = arg;
				intPtr = ((targ is string) ? IL2CPP.ManagedStringToIl2Cpp(targ as string) : IL2CPP.Il2CppObjectBaseToPtr(targ as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref arg;
			}
			ptr2 = intPtr;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref deselectIfNoTarget;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.MethodInfoStoreGeneric_SendPositionBasedEvent_Private_Void_Vector3_Vector3_Int32_Nullable_1_Int32_Func_4_Vector3_Vector3_TArg_EventBase_TArg_Boolean_0<TArg>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00007108 File Offset: 0x00005308
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 621624, RefRangeEnd = 621627, XrefRangeStart = 621622, XrefRangeEnd = 621624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateFocusedPanel(BaseRuntimePanel runtimePanel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(runtimePanel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.NativeMethodInfoPtr_UpdateFocusedPanel_Private_Void_BaseRuntimePanel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x00007164 File Offset: 0x00005364
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 621627, XrefRangeEnd = 621633, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static EventBase MakeTouchEvent(Touch touch, EventModifiers modifiers)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref touch;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref modifiers;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.NativeMethodInfoPtr_MakeTouchEvent_Private_Static_EventBase_Touch_EventModifiers_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventBase>(intPtr3) : null;
		}

		// Token: 0x06000111 RID: 273 RVA: 0x000071D0 File Offset: 0x000053D0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 621687, RefRangeEnd = 621688, XrefRangeStart = 621633, XrefRangeEnd = 621687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ProcessTouchEvents()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.NativeMethodInfoPtr_ProcessTouchEvents_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00007220 File Offset: 0x00005420
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 621706, RefRangeEnd = 621708, XrefRangeStart = 621688, XrefRangeEnd = 621706, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 GetRawMoveVector()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.NativeMethodInfoPtr_GetRawMoveVector_Private_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00007270 File Offset: 0x00005470
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 621713, RefRangeEnd = 621714, XrefRangeStart = 621708, XrefRangeEnd = 621713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ShouldSendMoveFromInput()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.NativeMethodInfoPtr_ShouldSendMoveFromInput_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000114 RID: 276 RVA: 0x000072C0 File Offset: 0x000054C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 621714, XrefRangeEnd = 621715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 GetLocalScreenPosition(Event evt, out Nullable<int> targetDisplay)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.NativeMethodInfoPtr_GetLocalScreenPosition_Private_Static_Vector2_Event_byref_Nullable_1_Int32_0, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			targetDisplay = ((intPtr4 == 0) ? null : new Nullable(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00007348 File Offset: 0x00005548
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 621738, RefRangeEnd = 621740, XrefRangeStart = 621715, XrefRangeEnd = 621738, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DefaultEventSystem()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00007394 File Offset: 0x00005594
		// Note: this type is marked as 'beforefieldinit'.
		static DefaultEventSystem()
		{
			Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "DefaultEventSystem");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr);
			DefaultEventSystem.NativeFieldInfoPtr_IsEditorRemoteConnected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, "IsEditorRemoteConnected");
			DefaultEventSystem.NativeFieldInfoPtr_m_Input = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, "m_Input");
			DefaultEventSystem.NativeFieldInfoPtr_m_HorizontalAxis = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, "m_HorizontalAxis");
			DefaultEventSystem.NativeFieldInfoPtr_m_VerticalAxis = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, "m_VerticalAxis");
			DefaultEventSystem.NativeFieldInfoPtr_m_SubmitButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, "m_SubmitButton");
			DefaultEventSystem.NativeFieldInfoPtr_m_CancelButton = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, "m_CancelButton");
			DefaultEventSystem.NativeFieldInfoPtr_m_InputActionsPerSecond = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, "m_InputActionsPerSecond");
			DefaultEventSystem.NativeFieldInfoPtr_m_RepeatDelay = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, "m_RepeatDelay");
			DefaultEventSystem.NativeFieldInfoPtr_m_SendingTouchEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, "m_SendingTouchEvents");
			DefaultEventSystem.NativeFieldInfoPtr_m_Event = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, "m_Event");
			DefaultEventSystem.NativeFieldInfoPtr_m_FocusedPanel = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, "m_FocusedPanel");
			DefaultEventSystem.NativeFieldInfoPtr_m_ConsecutiveMoveCount = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, "m_ConsecutiveMoveCount");
			DefaultEventSystem.NativeFieldInfoPtr_m_LastMoveVector = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, "m_LastMoveVector");
			DefaultEventSystem.NativeFieldInfoPtr_m_PrevActionTime = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, "m_PrevActionTime");
			DefaultEventSystem.NativeMethodInfoPtr_get_isAppFocused_Private_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, 100663418);
			DefaultEventSystem.NativeMethodInfoPtr_get_input_Internal_get_IInput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, 100663419);
			DefaultEventSystem.NativeMethodInfoPtr_GetDefaultInput_Private_IInput_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, 100663420);
			DefaultEventSystem.NativeMethodInfoPtr_ShouldIgnoreEventsOnAppNotFocused_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, 100663421);
			DefaultEventSystem.NativeMethodInfoPtr_get_focusedPanel_Public_get_BaseRuntimePanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, 100663422);
			DefaultEventSystem.NativeMethodInfoPtr_set_focusedPanel_Public_set_Void_BaseRuntimePanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, 100663423);
			DefaultEventSystem.NativeMethodInfoPtr_Update_Public_Void_UpdateMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, 100663424);
			DefaultEventSystem.NativeMethodInfoPtr_SendIMGUIEvents_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, 100663425);
			DefaultEventSystem.NativeMethodInfoPtr_SendInputEvents_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, 100663426);
			DefaultEventSystem.NativeMethodInfoPtr_SendFocusBasedEvent_Internal_Void_Func_2_TArg_EventBase_TArg_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, 100663427);
			DefaultEventSystem.NativeMethodInfoPtr_SendPositionBasedEvent_Private_Void_Vector3_Vector3_Int32_Nullable_1_Int32_Func_4_Vector3_Vector3_TArg_EventBase_TArg_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, 100663428);
			DefaultEventSystem.NativeMethodInfoPtr_UpdateFocusedPanel_Private_Void_BaseRuntimePanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, 100663429);
			DefaultEventSystem.NativeMethodInfoPtr_MakeTouchEvent_Private_Static_EventBase_Touch_EventModifiers_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, 100663430);
			DefaultEventSystem.NativeMethodInfoPtr_ProcessTouchEvents_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, 100663431);
			DefaultEventSystem.NativeMethodInfoPtr_GetRawMoveVector_Private_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, 100663432);
			DefaultEventSystem.NativeMethodInfoPtr_ShouldSendMoveFromInput_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, 100663433);
			DefaultEventSystem.NativeMethodInfoPtr_GetLocalScreenPosition_Private_Static_Vector2_Event_byref_Nullable_1_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, 100663434);
			DefaultEventSystem.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, 100663435);
		}

		// Token: 0x06000117 RID: 279 RVA: 0x000022B4 File Offset: 0x000004B4
		public DefaultEventSystem(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000118 RID: 280 RVA: 0x00007644 File Offset: 0x00005844
		// (set) Token: 0x06000119 RID: 281 RVA: 0x0000766F File Offset: 0x0000586F
		public unsafe static Func<bool> IsEditorRemoteConnected
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DefaultEventSystem.NativeFieldInfoPtr_IsEditorRemoteConnected, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<bool>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DefaultEventSystem.NativeFieldInfoPtr_IsEditorRemoteConnected, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600011A RID: 282 RVA: 0x00007684 File Offset: 0x00005884
		// (set) Token: 0x0600011B RID: 283 RVA: 0x000076B8 File Offset: 0x000058B8
		public unsafe DefaultEventSystem.IInput m_Input
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultEventSystem.NativeFieldInfoPtr_m_Input);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<DefaultEventSystem.IInput>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultEventSystem.NativeFieldInfoPtr_m_Input), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600011C RID: 284 RVA: 0x000076E0 File Offset: 0x000058E0
		// (set) Token: 0x0600011D RID: 285 RVA: 0x00007709 File Offset: 0x00005909
		public unsafe string m_HorizontalAxis
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultEventSystem.NativeFieldInfoPtr_m_HorizontalAxis);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultEventSystem.NativeFieldInfoPtr_m_HorizontalAxis), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00007730 File Offset: 0x00005930
		// (set) Token: 0x0600011F RID: 287 RVA: 0x00007759 File Offset: 0x00005959
		public unsafe string m_VerticalAxis
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultEventSystem.NativeFieldInfoPtr_m_VerticalAxis);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultEventSystem.NativeFieldInfoPtr_m_VerticalAxis), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000120 RID: 288 RVA: 0x00007780 File Offset: 0x00005980
		// (set) Token: 0x06000121 RID: 289 RVA: 0x000077A9 File Offset: 0x000059A9
		public unsafe string m_SubmitButton
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultEventSystem.NativeFieldInfoPtr_m_SubmitButton);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultEventSystem.NativeFieldInfoPtr_m_SubmitButton), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x06000122 RID: 290 RVA: 0x000077D0 File Offset: 0x000059D0
		// (set) Token: 0x06000123 RID: 291 RVA: 0x000077F9 File Offset: 0x000059F9
		public unsafe string m_CancelButton
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultEventSystem.NativeFieldInfoPtr_m_CancelButton);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultEventSystem.NativeFieldInfoPtr_m_CancelButton), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x06000124 RID: 292 RVA: 0x00007820 File Offset: 0x00005A20
		// (set) Token: 0x06000125 RID: 293 RVA: 0x00007848 File Offset: 0x00005A48
		public unsafe float m_InputActionsPerSecond
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultEventSystem.NativeFieldInfoPtr_m_InputActionsPerSecond);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultEventSystem.NativeFieldInfoPtr_m_InputActionsPerSecond)) = value;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000126 RID: 294 RVA: 0x0000786C File Offset: 0x00005A6C
		// (set) Token: 0x06000127 RID: 295 RVA: 0x00007894 File Offset: 0x00005A94
		public unsafe float m_RepeatDelay
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultEventSystem.NativeFieldInfoPtr_m_RepeatDelay);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultEventSystem.NativeFieldInfoPtr_m_RepeatDelay)) = value;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000128 RID: 296 RVA: 0x000078B8 File Offset: 0x00005AB8
		// (set) Token: 0x06000129 RID: 297 RVA: 0x000078E0 File Offset: 0x00005AE0
		public unsafe bool m_SendingTouchEvents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultEventSystem.NativeFieldInfoPtr_m_SendingTouchEvents);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultEventSystem.NativeFieldInfoPtr_m_SendingTouchEvents)) = value;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600012A RID: 298 RVA: 0x00007904 File Offset: 0x00005B04
		// (set) Token: 0x0600012B RID: 299 RVA: 0x00007938 File Offset: 0x00005B38
		public unsafe Event m_Event
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultEventSystem.NativeFieldInfoPtr_m_Event);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Event>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultEventSystem.NativeFieldInfoPtr_m_Event), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600012C RID: 300 RVA: 0x00007960 File Offset: 0x00005B60
		// (set) Token: 0x0600012D RID: 301 RVA: 0x00007994 File Offset: 0x00005B94
		public unsafe BaseRuntimePanel m_FocusedPanel
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultEventSystem.NativeFieldInfoPtr_m_FocusedPanel);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<BaseRuntimePanel>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultEventSystem.NativeFieldInfoPtr_m_FocusedPanel), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x0600012E RID: 302 RVA: 0x000079BC File Offset: 0x00005BBC
		// (set) Token: 0x0600012F RID: 303 RVA: 0x000079E4 File Offset: 0x00005BE4
		public unsafe int m_ConsecutiveMoveCount
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultEventSystem.NativeFieldInfoPtr_m_ConsecutiveMoveCount);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultEventSystem.NativeFieldInfoPtr_m_ConsecutiveMoveCount)) = value;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000130 RID: 304 RVA: 0x00007A08 File Offset: 0x00005C08
		// (set) Token: 0x06000131 RID: 305 RVA: 0x00007A30 File Offset: 0x00005C30
		public unsafe Vector2 m_LastMoveVector
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultEventSystem.NativeFieldInfoPtr_m_LastMoveVector);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultEventSystem.NativeFieldInfoPtr_m_LastMoveVector)) = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000132 RID: 306 RVA: 0x00007A54 File Offset: 0x00005C54
		// (set) Token: 0x06000133 RID: 307 RVA: 0x00007A7C File Offset: 0x00005C7C
		public unsafe float m_PrevActionTime
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultEventSystem.NativeFieldInfoPtr_m_PrevActionTime);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DefaultEventSystem.NativeFieldInfoPtr_m_PrevActionTime)) = value;
			}
		}

		// Token: 0x040000AF RID: 175
		private static readonly IntPtr NativeFieldInfoPtr_IsEditorRemoteConnected;

		// Token: 0x040000B0 RID: 176
		private static readonly IntPtr NativeFieldInfoPtr_m_Input;

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeFieldInfoPtr_m_HorizontalAxis;

		// Token: 0x040000B2 RID: 178
		private static readonly IntPtr NativeFieldInfoPtr_m_VerticalAxis;

		// Token: 0x040000B3 RID: 179
		private static readonly IntPtr NativeFieldInfoPtr_m_SubmitButton;

		// Token: 0x040000B4 RID: 180
		private static readonly IntPtr NativeFieldInfoPtr_m_CancelButton;

		// Token: 0x040000B5 RID: 181
		private static readonly IntPtr NativeFieldInfoPtr_m_InputActionsPerSecond;

		// Token: 0x040000B6 RID: 182
		private static readonly IntPtr NativeFieldInfoPtr_m_RepeatDelay;

		// Token: 0x040000B7 RID: 183
		private static readonly IntPtr NativeFieldInfoPtr_m_SendingTouchEvents;

		// Token: 0x040000B8 RID: 184
		private static readonly IntPtr NativeFieldInfoPtr_m_Event;

		// Token: 0x040000B9 RID: 185
		private static readonly IntPtr NativeFieldInfoPtr_m_FocusedPanel;

		// Token: 0x040000BA RID: 186
		private static readonly IntPtr NativeFieldInfoPtr_m_ConsecutiveMoveCount;

		// Token: 0x040000BB RID: 187
		private static readonly IntPtr NativeFieldInfoPtr_m_LastMoveVector;

		// Token: 0x040000BC RID: 188
		private static readonly IntPtr NativeFieldInfoPtr_m_PrevActionTime;

		// Token: 0x040000BD RID: 189
		private static readonly IntPtr NativeMethodInfoPtr_get_isAppFocused_Private_get_Boolean_0;

		// Token: 0x040000BE RID: 190
		private static readonly IntPtr NativeMethodInfoPtr_get_input_Internal_get_IInput_0;

		// Token: 0x040000BF RID: 191
		private static readonly IntPtr NativeMethodInfoPtr_GetDefaultInput_Private_IInput_0;

		// Token: 0x040000C0 RID: 192
		private static readonly IntPtr NativeMethodInfoPtr_ShouldIgnoreEventsOnAppNotFocused_Private_Boolean_0;

		// Token: 0x040000C1 RID: 193
		private static readonly IntPtr NativeMethodInfoPtr_get_focusedPanel_Public_get_BaseRuntimePanel_0;

		// Token: 0x040000C2 RID: 194
		private static readonly IntPtr NativeMethodInfoPtr_set_focusedPanel_Public_set_Void_BaseRuntimePanel_0;

		// Token: 0x040000C3 RID: 195
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_UpdateMode_0;

		// Token: 0x040000C4 RID: 196
		private static readonly IntPtr NativeMethodInfoPtr_SendIMGUIEvents_Private_Void_0;

		// Token: 0x040000C5 RID: 197
		private static readonly IntPtr NativeMethodInfoPtr_SendInputEvents_Private_Void_0;

		// Token: 0x040000C6 RID: 198
		private static readonly IntPtr NativeMethodInfoPtr_SendFocusBasedEvent_Internal_Void_Func_2_TArg_EventBase_TArg_0;

		// Token: 0x040000C7 RID: 199
		private static readonly IntPtr NativeMethodInfoPtr_SendPositionBasedEvent_Private_Void_Vector3_Vector3_Int32_Nullable_1_Int32_Func_4_Vector3_Vector3_TArg_EventBase_TArg_Boolean_0;

		// Token: 0x040000C8 RID: 200
		private static readonly IntPtr NativeMethodInfoPtr_UpdateFocusedPanel_Private_Void_BaseRuntimePanel_0;

		// Token: 0x040000C9 RID: 201
		private static readonly IntPtr NativeMethodInfoPtr_MakeTouchEvent_Private_Static_EventBase_Touch_EventModifiers_0;

		// Token: 0x040000CA RID: 202
		private static readonly IntPtr NativeMethodInfoPtr_ProcessTouchEvents_Private_Boolean_0;

		// Token: 0x040000CB RID: 203
		private static readonly IntPtr NativeMethodInfoPtr_GetRawMoveVector_Private_Vector2_0;

		// Token: 0x040000CC RID: 204
		private static readonly IntPtr NativeMethodInfoPtr_ShouldSendMoveFromInput_Private_Boolean_0;

		// Token: 0x040000CD RID: 205
		private static readonly IntPtr NativeMethodInfoPtr_GetLocalScreenPosition_Private_Static_Vector2_Event_byref_Nullable_1_Int32_0;

		// Token: 0x040000CE RID: 206
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x02000017 RID: 23
		public enum UpdateMode
		{
			// Token: 0x040000D0 RID: 208
			Always,
			// Token: 0x040000D1 RID: 209
			IgnoreIfAppNotFocused
		}

		// Token: 0x02000018 RID: 24
		public class IInput : Il2CppObjectBase
		{
			// Token: 0x06000135 RID: 309 RVA: 0x00007AA8 File Offset: 0x00005CA8
			[CallerCount(0)]
			public unsafe virtual bool GetButtonDown(string button)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(button);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultEventSystem.IInput.NativeMethodInfoPtr_GetButtonDown_Public_Abstract_Virtual_New_Boolean_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000136 RID: 310 RVA: 0x00007B1C File Offset: 0x00005D1C
			[CallerCount(0)]
			public unsafe virtual float GetAxisRaw(string axis)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(axis);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultEventSystem.IInput.NativeMethodInfoPtr_GetAxisRaw_Public_Abstract_Virtual_New_Single_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000054 RID: 84
			// (get) Token: 0x06000137 RID: 311 RVA: 0x00007B90 File Offset: 0x00005D90
			public unsafe virtual int touchCount
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultEventSystem.IInput.NativeMethodInfoPtr_get_touchCount_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000138 RID: 312 RVA: 0x00007BEC File Offset: 0x00005DEC
			[CallerCount(0)]
			public unsafe virtual Touch GetTouch(int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultEventSystem.IInput.NativeMethodInfoPtr_GetTouch_Public_Abstract_Virtual_New_Touch_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000055 RID: 85
			// (get) Token: 0x06000139 RID: 313 RVA: 0x00007C5C File Offset: 0x00005E5C
			public unsafe virtual bool mousePresent
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultEventSystem.IInput.NativeMethodInfoPtr_get_mousePresent_Public_Abstract_Virtual_New_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600013A RID: 314 RVA: 0x00007CB8 File Offset: 0x00005EB8
			// Note: this type is marked as 'beforefieldinit'.
			static IInput()
			{
				Il2CppClassPointerStore<DefaultEventSystem.IInput>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, "IInput");
				DefaultEventSystem.IInput.NativeMethodInfoPtr_GetButtonDown_Public_Abstract_Virtual_New_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem.IInput>.NativeClassPtr, 100663437);
				DefaultEventSystem.IInput.NativeMethodInfoPtr_GetAxisRaw_Public_Abstract_Virtual_New_Single_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem.IInput>.NativeClassPtr, 100663438);
				DefaultEventSystem.IInput.NativeMethodInfoPtr_get_touchCount_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem.IInput>.NativeClassPtr, 100663439);
				DefaultEventSystem.IInput.NativeMethodInfoPtr_GetTouch_Public_Abstract_Virtual_New_Touch_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem.IInput>.NativeClassPtr, 100663440);
				DefaultEventSystem.IInput.NativeMethodInfoPtr_get_mousePresent_Public_Abstract_Virtual_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem.IInput>.NativeClassPtr, 100663441);
			}

			// Token: 0x0600013B RID: 315 RVA: 0x000069D2 File Offset: 0x00004BD2
			public IInput(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040000D2 RID: 210
			private static readonly IntPtr NativeMethodInfoPtr_GetButtonDown_Public_Abstract_Virtual_New_Boolean_String_0;

			// Token: 0x040000D3 RID: 211
			private static readonly IntPtr NativeMethodInfoPtr_GetAxisRaw_Public_Abstract_Virtual_New_Single_String_0;

			// Token: 0x040000D4 RID: 212
			private static readonly IntPtr NativeMethodInfoPtr_get_touchCount_Public_Abstract_Virtual_New_get_Int32_0;

			// Token: 0x040000D5 RID: 213
			private static readonly IntPtr NativeMethodInfoPtr_GetTouch_Public_Abstract_Virtual_New_Touch_Int32_0;

			// Token: 0x040000D6 RID: 214
			private static readonly IntPtr NativeMethodInfoPtr_get_mousePresent_Public_Abstract_Virtual_New_get_Boolean_0;
		}

		// Token: 0x02000019 RID: 25
		public class Input : Object
		{
			// Token: 0x0600013C RID: 316 RVA: 0x00007D40 File Offset: 0x00005F40
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 621269, XrefRangeEnd = 621270, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool GetButtonDown(string button)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(button);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.Input.NativeMethodInfoPtr_GetButtonDown_Public_Virtual_Final_New_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600013D RID: 317 RVA: 0x00007DA8 File Offset: 0x00005FA8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 621270, XrefRangeEnd = 621271, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual float GetAxisRaw(string axis)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(axis);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.Input.NativeMethodInfoPtr_GetAxisRaw_Public_Virtual_Final_New_Single_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000056 RID: 86
			// (get) Token: 0x0600013E RID: 318 RVA: 0x00007E10 File Offset: 0x00006010
			public unsafe virtual int touchCount
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 621271, XrefRangeEnd = 621272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.Input.NativeMethodInfoPtr_get_touchCount_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600013F RID: 319 RVA: 0x00007E60 File Offset: 0x00006060
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 621272, XrefRangeEnd = 621273, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual Touch GetTouch(int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.Input.NativeMethodInfoPtr_GetTouch_Public_Virtual_Final_New_Touch_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000057 RID: 87
			// (get) Token: 0x06000140 RID: 320 RVA: 0x00007EC4 File Offset: 0x000060C4
			public unsafe virtual bool mousePresent
			{
				[CallerCount(0)]
				[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 621273, XrefRangeEnd = 621274, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.Input.NativeMethodInfoPtr_get_mousePresent_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000141 RID: 321 RVA: 0x00007F14 File Offset: 0x00006114
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Input()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultEventSystem.Input>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.Input.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000142 RID: 322 RVA: 0x00007F60 File Offset: 0x00006160
			// Note: this type is marked as 'beforefieldinit'.
			static Input()
			{
				Il2CppClassPointerStore<DefaultEventSystem.Input>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, "Input");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultEventSystem.Input>.NativeClassPtr);
				DefaultEventSystem.Input.NativeMethodInfoPtr_GetButtonDown_Public_Virtual_Final_New_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem.Input>.NativeClassPtr, 100663442);
				DefaultEventSystem.Input.NativeMethodInfoPtr_GetAxisRaw_Public_Virtual_Final_New_Single_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem.Input>.NativeClassPtr, 100663443);
				DefaultEventSystem.Input.NativeMethodInfoPtr_get_touchCount_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem.Input>.NativeClassPtr, 100663444);
				DefaultEventSystem.Input.NativeMethodInfoPtr_GetTouch_Public_Virtual_Final_New_Touch_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem.Input>.NativeClassPtr, 100663445);
				DefaultEventSystem.Input.NativeMethodInfoPtr_get_mousePresent_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem.Input>.NativeClassPtr, 100663446);
				DefaultEventSystem.Input.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem.Input>.NativeClassPtr, 100663447);
			}

			// Token: 0x06000143 RID: 323 RVA: 0x000022B4 File Offset: 0x000004B4
			public Input(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040000D7 RID: 215
			private static readonly IntPtr NativeMethodInfoPtr_GetButtonDown_Public_Virtual_Final_New_Boolean_String_0;

			// Token: 0x040000D8 RID: 216
			private static readonly IntPtr NativeMethodInfoPtr_GetAxisRaw_Public_Virtual_Final_New_Single_String_0;

			// Token: 0x040000D9 RID: 217
			private static readonly IntPtr NativeMethodInfoPtr_get_touchCount_Public_Virtual_Final_New_get_Int32_0;

			// Token: 0x040000DA RID: 218
			private static readonly IntPtr NativeMethodInfoPtr_GetTouch_Public_Virtual_Final_New_Touch_Int32_0;

			// Token: 0x040000DB RID: 219
			private static readonly IntPtr NativeMethodInfoPtr_get_mousePresent_Public_Virtual_Final_New_get_Boolean_0;

			// Token: 0x040000DC RID: 220
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200001A RID: 26
		public class NoInput : Object
		{
			// Token: 0x06000144 RID: 324 RVA: 0x00008004 File Offset: 0x00006204
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe virtual bool GetButtonDown(string button)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(button);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.NoInput.NativeMethodInfoPtr_GetButtonDown_Public_Virtual_Final_New_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000145 RID: 325 RVA: 0x0000806C File Offset: 0x0000626C
			[CallerCount(0)]
			public unsafe virtual float GetAxisRaw(string axis)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(axis);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.NoInput.NativeMethodInfoPtr_GetAxisRaw_Public_Virtual_Final_New_Single_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000058 RID: 88
			// (get) Token: 0x06000146 RID: 326 RVA: 0x000080D4 File Offset: 0x000062D4
			public unsafe virtual int touchCount
			{
				[CallerCount(113)]
				[CachedScanResults(RefRangeStart = 36323, RefRangeEnd = 36436, XrefRangeStart = 36323, XrefRangeEnd = 36436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.NoInput.NativeMethodInfoPtr_get_touchCount_Public_Virtual_Final_New_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000147 RID: 327 RVA: 0x00008124 File Offset: 0x00006324
			[CallerCount(0)]
			public unsafe virtual Touch GetTouch(int index)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref index;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.NoInput.NativeMethodInfoPtr_GetTouch_Public_Virtual_Final_New_Touch_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x17000059 RID: 89
			// (get) Token: 0x06000148 RID: 328 RVA: 0x00008188 File Offset: 0x00006388
			public unsafe virtual bool mousePresent
			{
				[CallerCount(256)]
				[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.NoInput.NativeMethodInfoPtr_get_mousePresent_Public_Virtual_Final_New_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000149 RID: 329 RVA: 0x000081D8 File Offset: 0x000063D8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe NoInput()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultEventSystem.NoInput>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.NoInput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600014A RID: 330 RVA: 0x00008224 File Offset: 0x00006424
			// Note: this type is marked as 'beforefieldinit'.
			static NoInput()
			{
				Il2CppClassPointerStore<DefaultEventSystem.NoInput>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, "NoInput");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultEventSystem.NoInput>.NativeClassPtr);
				DefaultEventSystem.NoInput.NativeMethodInfoPtr_GetButtonDown_Public_Virtual_Final_New_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem.NoInput>.NativeClassPtr, 100663448);
				DefaultEventSystem.NoInput.NativeMethodInfoPtr_GetAxisRaw_Public_Virtual_Final_New_Single_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem.NoInput>.NativeClassPtr, 100663449);
				DefaultEventSystem.NoInput.NativeMethodInfoPtr_get_touchCount_Public_Virtual_Final_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem.NoInput>.NativeClassPtr, 100663450);
				DefaultEventSystem.NoInput.NativeMethodInfoPtr_GetTouch_Public_Virtual_Final_New_Touch_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem.NoInput>.NativeClassPtr, 100663451);
				DefaultEventSystem.NoInput.NativeMethodInfoPtr_get_mousePresent_Public_Virtual_Final_New_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem.NoInput>.NativeClassPtr, 100663452);
				DefaultEventSystem.NoInput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem.NoInput>.NativeClassPtr, 100663453);
			}

			// Token: 0x0600014B RID: 331 RVA: 0x000022B4 File Offset: 0x000004B4
			public NoInput(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040000DD RID: 221
			private static readonly IntPtr NativeMethodInfoPtr_GetButtonDown_Public_Virtual_Final_New_Boolean_String_0;

			// Token: 0x040000DE RID: 222
			private static readonly IntPtr NativeMethodInfoPtr_GetAxisRaw_Public_Virtual_Final_New_Single_String_0;

			// Token: 0x040000DF RID: 223
			private static readonly IntPtr NativeMethodInfoPtr_get_touchCount_Public_Virtual_Final_New_get_Int32_0;

			// Token: 0x040000E0 RID: 224
			private static readonly IntPtr NativeMethodInfoPtr_GetTouch_Public_Virtual_Final_New_Touch_Int32_0;

			// Token: 0x040000E1 RID: 225
			private static readonly IntPtr NativeMethodInfoPtr_get_mousePresent_Public_Virtual_Final_New_get_Boolean_0;

			// Token: 0x040000E2 RID: 226
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200001B RID: 27
		[ObfuscatedName("UnityEngine.UIElements.DefaultEventSystem/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique : Object
		{
			// Token: 0x0600014C RID: 332 RVA: 0x000082C8 File Offset: 0x000064C8
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600014D RID: 333 RVA: 0x00008314 File Offset: 0x00006514
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 621274, XrefRangeEnd = 621279, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EventBase _SendIMGUIEvents_b__23_0(DefaultEventSystem self)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(self);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeMethodInfoPtr__SendIMGUIEvents_b__23_0_Internal_EventBase_DefaultEventSystem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventBase>(intPtr3) : null;
				}
			}

			// Token: 0x0600014E RID: 334 RVA: 0x00008384 File Offset: 0x00006584
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 621279, XrefRangeEnd = 621285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EventBase _SendIMGUIEvents_b__23_1(Vector3 panelPosition, Vector3 panelDelta, DefaultEventSystem self)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref panelPosition;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref panelDelta;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(self);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeMethodInfoPtr__SendIMGUIEvents_b__23_1_Internal_EventBase_Vector3_Vector3_DefaultEventSystem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventBase>(intPtr3) : null;
			}

			// Token: 0x0600014F RID: 335 RVA: 0x00008418 File Offset: 0x00006618
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 621285, XrefRangeEnd = 621292, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EventBase _SendIMGUIEvents_b__23_2(Vector3 panelPosition, Vector3 panelDelta, DefaultEventSystem self)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref panelPosition;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref panelDelta;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(self);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeMethodInfoPtr__SendIMGUIEvents_b__23_2_Internal_EventBase_Vector3_Vector3_DefaultEventSystem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventBase>(intPtr3) : null;
			}

			// Token: 0x06000150 RID: 336 RVA: 0x000084AC File Offset: 0x000066AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 621292, XrefRangeEnd = 621295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EventBase _SendInputEvents_b__24_0(DefaultEventSystem self)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(self);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeMethodInfoPtr__SendInputEvents_b__24_0_Internal_EventBase_DefaultEventSystem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventBase>(intPtr3) : null;
				}
			}

			// Token: 0x06000151 RID: 337 RVA: 0x0000851C File Offset: 0x0000671C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 621295, XrefRangeEnd = 621301, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EventBase _SendInputEvents_b__24_1(DefaultEventSystem self)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(self);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeMethodInfoPtr__SendInputEvents_b__24_1_Internal_EventBase_DefaultEventSystem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventBase>(intPtr3) : null;
				}
			}

			// Token: 0x06000152 RID: 338 RVA: 0x0000858C File Offset: 0x0000678C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 621301, XrefRangeEnd = 621331, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EventBase _SendInputEvents_b__24_2(DefaultEventSystem self)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(self);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeMethodInfoPtr__SendInputEvents_b__24_2_Internal_EventBase_DefaultEventSystem_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventBase>(intPtr3) : null;
				}
			}

			// Token: 0x06000153 RID: 339 RVA: 0x000085FC File Offset: 0x000067FC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 621331, XrefRangeEnd = 621353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe EventBase _ProcessTouchEvents_b__30_0(Vector3 panelPosition, Vector3 panelDelta, Touch _touch)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref panelPosition;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref panelDelta;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref _touch;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeMethodInfoPtr__ProcessTouchEvents_b__30_0_Internal_EventBase_Vector3_Vector3_Touch_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventBase>(intPtr3) : null;
			}

			// Token: 0x06000154 RID: 340 RVA: 0x0000868C File Offset: 0x0000688C
			[CallerCount(256)]
			[CachedScanResults(RefRangeStart = 23541, RefRangeEnd = 23797, XrefRangeStart = 23541, XrefRangeEnd = 23797, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool __cctor_b__41_0()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeMethodInfoPtr___cctor_b__41_0_Internal_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000155 RID: 341 RVA: 0x000086DC File Offset: 0x000068DC
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique()
			{
				Il2CppClassPointerStore<DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique>.NativeClassPtr);
				DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique>.NativeClassPtr, "<>9");
				DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeFieldInfoPtr___9__23_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique>.NativeClassPtr, "<>9__23_0");
				DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeFieldInfoPtr___9__23_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique>.NativeClassPtr, "<>9__23_1");
				DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeFieldInfoPtr___9__23_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique>.NativeClassPtr, "<>9__23_2");
				DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeFieldInfoPtr___9__24_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique>.NativeClassPtr, "<>9__24_0");
				DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeFieldInfoPtr___9__24_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique>.NativeClassPtr, "<>9__24_1");
				DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeFieldInfoPtr___9__24_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique>.NativeClassPtr, "<>9__24_2");
				DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeFieldInfoPtr___9__30_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique>.NativeClassPtr, "<>9__30_0");
				DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique>.NativeClassPtr, 100663455);
				DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeMethodInfoPtr__SendIMGUIEvents_b__23_0_Internal_EventBase_DefaultEventSystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique>.NativeClassPtr, 100663456);
				DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeMethodInfoPtr__SendIMGUIEvents_b__23_1_Internal_EventBase_Vector3_Vector3_DefaultEventSystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique>.NativeClassPtr, 100663457);
				DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeMethodInfoPtr__SendIMGUIEvents_b__23_2_Internal_EventBase_Vector3_Vector3_DefaultEventSystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique>.NativeClassPtr, 100663458);
				DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeMethodInfoPtr__SendInputEvents_b__24_0_Internal_EventBase_DefaultEventSystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique>.NativeClassPtr, 100663459);
				DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeMethodInfoPtr__SendInputEvents_b__24_1_Internal_EventBase_DefaultEventSystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique>.NativeClassPtr, 100663460);
				DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeMethodInfoPtr__SendInputEvents_b__24_2_Internal_EventBase_DefaultEventSystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique>.NativeClassPtr, 100663461);
				DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeMethodInfoPtr__ProcessTouchEvents_b__30_0_Internal_EventBase_Vector3_Vector3_Touch_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique>.NativeClassPtr, 100663462);
				DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeMethodInfoPtr___cctor_b__41_0_Internal_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique>.NativeClassPtr, 100663463);
			}

			// Token: 0x06000156 RID: 342 RVA: 0x000022B4 File Offset: 0x000004B4
			public ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700005A RID: 90
			// (get) Token: 0x06000157 RID: 343 RVA: 0x0000885C File Offset: 0x00006A5C
			// (set) Token: 0x06000158 RID: 344 RVA: 0x00008887 File Offset: 0x00006A87
			public unsafe static DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700005B RID: 91
			// (get) Token: 0x06000159 RID: 345 RVA: 0x0000889C File Offset: 0x00006A9C
			// (set) Token: 0x0600015A RID: 346 RVA: 0x000088C7 File Offset: 0x00006AC7
			public unsafe static Func<DefaultEventSystem, EventBase> __9__23_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeFieldInfoPtr___9__23_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<DefaultEventSystem, EventBase>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeFieldInfoPtr___9__23_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700005C RID: 92
			// (get) Token: 0x0600015B RID: 347 RVA: 0x000088DC File Offset: 0x00006ADC
			// (set) Token: 0x0600015C RID: 348 RVA: 0x00008907 File Offset: 0x00006B07
			public unsafe static Func<Vector3, Vector3, DefaultEventSystem, EventBase> __9__23_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeFieldInfoPtr___9__23_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Vector3, Vector3, DefaultEventSystem, EventBase>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeFieldInfoPtr___9__23_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700005D RID: 93
			// (get) Token: 0x0600015D RID: 349 RVA: 0x0000891C File Offset: 0x00006B1C
			// (set) Token: 0x0600015E RID: 350 RVA: 0x00008947 File Offset: 0x00006B47
			public unsafe static Func<Vector3, Vector3, DefaultEventSystem, EventBase> __9__23_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeFieldInfoPtr___9__23_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Vector3, Vector3, DefaultEventSystem, EventBase>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeFieldInfoPtr___9__23_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700005E RID: 94
			// (get) Token: 0x0600015F RID: 351 RVA: 0x0000895C File Offset: 0x00006B5C
			// (set) Token: 0x06000160 RID: 352 RVA: 0x00008987 File Offset: 0x00006B87
			public unsafe static Func<DefaultEventSystem, EventBase> __9__24_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeFieldInfoPtr___9__24_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<DefaultEventSystem, EventBase>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeFieldInfoPtr___9__24_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700005F RID: 95
			// (get) Token: 0x06000161 RID: 353 RVA: 0x0000899C File Offset: 0x00006B9C
			// (set) Token: 0x06000162 RID: 354 RVA: 0x000089C7 File Offset: 0x00006BC7
			public unsafe static Func<DefaultEventSystem, EventBase> __9__24_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeFieldInfoPtr___9__24_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<DefaultEventSystem, EventBase>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeFieldInfoPtr___9__24_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000060 RID: 96
			// (get) Token: 0x06000163 RID: 355 RVA: 0x000089DC File Offset: 0x00006BDC
			// (set) Token: 0x06000164 RID: 356 RVA: 0x00008A07 File Offset: 0x00006C07
			public unsafe static Func<DefaultEventSystem, EventBase> __9__24_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeFieldInfoPtr___9__24_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<DefaultEventSystem, EventBase>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeFieldInfoPtr___9__24_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000061 RID: 97
			// (get) Token: 0x06000165 RID: 357 RVA: 0x00008A1C File Offset: 0x00006C1C
			// (set) Token: 0x06000166 RID: 358 RVA: 0x00008A47 File Offset: 0x00006C47
			public unsafe static Func<Vector3, Vector3, Touch, EventBase> __9__30_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeFieldInfoPtr___9__30_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Vector3, Vector3, Touch, EventBase>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(DefaultEventSystem.ObjectCompilerGeneratedNPrivateSealedObFu2DeEv4FuVeToVeUnique.NativeFieldInfoPtr___9__30_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040000E3 RID: 227
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x040000E4 RID: 228
			private static readonly IntPtr NativeFieldInfoPtr___9__23_0;

			// Token: 0x040000E5 RID: 229
			private static readonly IntPtr NativeFieldInfoPtr___9__23_1;

			// Token: 0x040000E6 RID: 230
			private static readonly IntPtr NativeFieldInfoPtr___9__23_2;

			// Token: 0x040000E7 RID: 231
			private static readonly IntPtr NativeFieldInfoPtr___9__24_0;

			// Token: 0x040000E8 RID: 232
			private static readonly IntPtr NativeFieldInfoPtr___9__24_1;

			// Token: 0x040000E9 RID: 233
			private static readonly IntPtr NativeFieldInfoPtr___9__24_2;

			// Token: 0x040000EA RID: 234
			private static readonly IntPtr NativeFieldInfoPtr___9__30_0;

			// Token: 0x040000EB RID: 235
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040000EC RID: 236
			private static readonly IntPtr NativeMethodInfoPtr__SendIMGUIEvents_b__23_0_Internal_EventBase_DefaultEventSystem_0;

			// Token: 0x040000ED RID: 237
			private static readonly IntPtr NativeMethodInfoPtr__SendIMGUIEvents_b__23_1_Internal_EventBase_Vector3_Vector3_DefaultEventSystem_0;

			// Token: 0x040000EE RID: 238
			private static readonly IntPtr NativeMethodInfoPtr__SendIMGUIEvents_b__23_2_Internal_EventBase_Vector3_Vector3_DefaultEventSystem_0;

			// Token: 0x040000EF RID: 239
			private static readonly IntPtr NativeMethodInfoPtr__SendInputEvents_b__24_0_Internal_EventBase_DefaultEventSystem_0;

			// Token: 0x040000F0 RID: 240
			private static readonly IntPtr NativeMethodInfoPtr__SendInputEvents_b__24_1_Internal_EventBase_DefaultEventSystem_0;

			// Token: 0x040000F1 RID: 241
			private static readonly IntPtr NativeMethodInfoPtr__SendInputEvents_b__24_2_Internal_EventBase_DefaultEventSystem_0;

			// Token: 0x040000F2 RID: 242
			private static readonly IntPtr NativeMethodInfoPtr__ProcessTouchEvents_b__30_0_Internal_EventBase_Vector3_Vector3_Touch_0;

			// Token: 0x040000F3 RID: 243
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__41_0_Internal_Boolean_0;
		}

		// Token: 0x0200001C RID: 28
		private sealed class MethodInfoStoreGeneric_SendFocusBasedEvent_Internal_Void_Func_2_TArg_EventBase_TArg_0<TArg>
		{
			// Token: 0x040000F4 RID: 244
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(DefaultEventSystem.NativeMethodInfoPtr_SendFocusBasedEvent_Internal_Void_Func_2_TArg_EventBase_TArg_0, Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TArg>.NativeClassPtr)) }))));
		}

		// Token: 0x0200001D RID: 29
		private sealed class MethodInfoStoreGeneric_SendPositionBasedEvent_Private_Void_Vector3_Vector3_Int32_Nullable_1_Int32_Func_4_Vector3_Vector3_TArg_EventBase_TArg_Boolean_0<TArg>
		{
			// Token: 0x040000F5 RID: 245
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(DefaultEventSystem.NativeMethodInfoPtr_SendPositionBasedEvent_Private_Void_Vector3_Vector3_Int32_Nullable_1_Int32_Func_4_Vector3_Vector3_TArg_EventBase_TArg_Boolean_0, Il2CppClassPointerStore<DefaultEventSystem>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TArg>.NativeClassPtr)) }))));
		}

		// Token: 0x0200001E RID: 30
		[Serializable]
		public sealed class <>c
		{
		}
	}
}
