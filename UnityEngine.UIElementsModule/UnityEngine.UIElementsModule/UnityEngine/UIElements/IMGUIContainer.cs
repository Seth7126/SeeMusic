using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Unity.Profiling;

namespace UnityEngine.UIElements
{
	// Token: 0x0200003B RID: 59
	public class IMGUIContainer : VisualElement
	{
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x06000282 RID: 642 RVA: 0x0000D350 File Offset: 0x0000B550
		// (set) Token: 0x06000283 RID: 643 RVA: 0x0000D3A8 File Offset: 0x0000B5A8
		public unsafe Action onGUIHandler
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_get_onGUIHandler_Public_get_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Action>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622821, XrefRangeEnd = 622825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_set_onGUIHandler_Public_set_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x06000284 RID: 644 RVA: 0x0000D404 File Offset: 0x0000B604
		public unsafe ObjectGUIState guiState
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 622834, RefRangeEnd = 622835, XrefRangeStart = 622825, XrefRangeEnd = 622834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_get_guiState_Internal_get_ObjectGUIState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObjectGUIState>(intPtr3) : null;
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000285 RID: 645 RVA: 0x0000D45C File Offset: 0x0000B65C
		// (set) Token: 0x06000286 RID: 646 RVA: 0x0000D4AC File Offset: 0x0000B6AC
		public unsafe Rect lastWorldClip
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_get_lastWorldClip_Internal_get_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_set_lastWorldClip_Internal_set_Void_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000287 RID: 647 RVA: 0x0000D500 File Offset: 0x0000B700
		// (set) Token: 0x060002E0 RID: 736 RVA: 0x0000EF7C File Offset: 0x0000D17C
		public unsafe bool cullingEnabled
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_get_cullingEnabled_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				this.m_CullingEnabled = value;
				base.IncrementVersion(VersionChangeType.Repaint);
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000288 RID: 648 RVA: 0x0000D550 File Offset: 0x0000B750
		public unsafe GUILayoutUtility.LayoutCache cache
		{
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 622840, RefRangeEnd = 622850, XrefRangeStart = 622835, XrefRangeEnd = 622840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_get_cache_Private_get_LayoutCache_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GUILayoutUtility.LayoutCache>(intPtr3) : null;
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000289 RID: 649 RVA: 0x0000D5A8 File Offset: 0x0000B7A8
		public unsafe float layoutMeasuredWidth
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622850, XrefRangeEnd = 622853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_get_layoutMeasuredWidth_Private_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x0600028A RID: 650 RVA: 0x0000D5F8 File Offset: 0x0000B7F8
		public unsafe float layoutMeasuredHeight
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622853, XrefRangeEnd = 622856, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_get_layoutMeasuredHeight_Private_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x0600028B RID: 651 RVA: 0x0000D648 File Offset: 0x0000B848
		// (set) Token: 0x0600028C RID: 652 RVA: 0x0000D698 File Offset: 0x0000B898
		public unsafe ContextType contextType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_get_contextType_Public_get_ContextType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_set_contextType_Public_set_Void_ContextType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x0600028D RID: 653 RVA: 0x0000D6EC File Offset: 0x0000B8EC
		// (set) Token: 0x060002E1 RID: 737 RVA: 0x00003789 File Offset: 0x00001989
		public unsafe bool focusOnlyIfHasFocusableControls
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_get_focusOnlyIfHasFocusableControls_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			set
			{
				throw new NotSupportedException("Method unstripping failed");
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x0600028E RID: 654 RVA: 0x0000D73C File Offset: 0x0000B93C
		public unsafe override bool canGrabFocus
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMGUIContainer.NativeMethodInfoPtr_get_canGrabFocus_Public_Virtual_get_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000D798 File Offset: 0x0000B998
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622856, XrefRangeEnd = 622857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IMGUIContainer()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000D7E4 File Offset: 0x0000B9E4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 622895, RefRangeEnd = 622896, XrefRangeStart = 622857, XrefRangeEnd = 622895, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IMGUIContainer(Action onGUIHandler)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(onGUIHandler);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr__ctor_Public_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000D848 File Offset: 0x0000BA48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622896, XrefRangeEnd = 622907, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnGenerateVisualContent(MeshGenerationContext mgc)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mgc);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_OnGenerateVisualContent_Private_Void_MeshGenerationContext_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0000D8A4 File Offset: 0x0000BAA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622907, XrefRangeEnd = 622919, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveGlobals()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_SaveGlobals_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0000D8E8 File Offset: 0x0000BAE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622919, XrefRangeEnd = 622931, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RestoreGlobals()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_RestoreGlobals_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0000D92C File Offset: 0x0000BB2C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 623084, RefRangeEnd = 623087, XrefRangeStart = 622931, XrefRangeEnd = 623084, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoOnGUI(Event evt, Matrix4x4 parentTransform, Rect clippingRect, bool isComputingLayout, Rect layoutSize, Action onGUIHandler, bool canAffectFocus = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref parentTransform;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clippingRect;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref isComputingLayout;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref layoutSize;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onGUIHandler);
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref canAffectFocus;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_DoOnGUI_Private_Void_Event_Matrix4x4_Rect_Boolean_Rect_Action_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0000D9FC File Offset: 0x0000BBFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623087, XrefRangeEnd = 623088, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MarkDirtyLayout()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_MarkDirtyLayout_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0000DA40 File Offset: 0x0000BC40
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623088, XrefRangeEnd = 623094, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void HandleEvent(EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMGUIContainer.NativeMethodInfoPtr_HandleEvent_Public_Virtual_Void_EventBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0000DAA4 File Offset: 0x0000BCA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623094, XrefRangeEnd = 623113, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DoIMGUIRepaint()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_DoIMGUIRepaint_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000DAE8 File Offset: 0x0000BCE8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 623147, RefRangeEnd = 623149, XrefRangeStart = 623113, XrefRangeEnd = 623147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SendEventToIMGUI(EventBase evt, bool canAffectFocus = true, bool verifyBounds = true)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref canAffectFocus;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref verifyBounds;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_SendEventToIMGUI_Internal_Boolean_EventBase_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000DB78 File Offset: 0x0000BD78
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 623157, RefRangeEnd = 623159, XrefRangeStart = 623149, XrefRangeEnd = 623157, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool SendEventToIMGUIRaw(EventBase evt, bool canAffectFocus, bool verifyBounds)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref canAffectFocus;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref verifyBounds;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_SendEventToIMGUIRaw_Private_Boolean_EventBase_Boolean_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000DC08 File Offset: 0x0000BE08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 623185, RefRangeEnd = 623186, XrefRangeStart = 623159, XrefRangeEnd = 623185, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool VerifyBounds(EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_VerifyBounds_Private_Boolean_EventBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000DC70 File Offset: 0x0000BE70
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623186, XrefRangeEnd = 623194, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsContainerCapturingTheMouse()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_IsContainerCapturingTheMouse_Private_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000DCC0 File Offset: 0x0000BEC0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 623230, RefRangeEnd = 623231, XrefRangeStart = 623194, XrefRangeEnd = 623230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsLocalEvent(EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_IsLocalEvent_Private_Boolean_EventBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000DD28 File Offset: 0x0000BF28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 623252, RefRangeEnd = 623253, XrefRangeStart = 623231, XrefRangeEnd = 623252, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsEventInsideLocalWindow(EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_IsEventInsideLocalWindow_Private_Boolean_EventBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0000DD90 File Offset: 0x0000BF90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623253, XrefRangeEnd = 623260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool IsDockAreaMouseUp(EventBase evt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_IsDockAreaMouseUp_Private_Static_Boolean_EventBase_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0000DDE8 File Offset: 0x0000BFE8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 623272, RefRangeEnd = 623273, XrefRangeStart = 623260, XrefRangeEnd = 623272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HandleIMGUIEvent(Event e, bool canAffectFocus)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref canAffectFocus;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_HandleIMGUIEvent_Private_Boolean_Event_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0000DE64 File Offset: 0x0000C064
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 623285, RefRangeEnd = 623286, XrefRangeStart = 623273, XrefRangeEnd = 623285, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HandleIMGUIEvent(Event e, Action onGUIHandler, bool canAffectFocus)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onGUIHandler);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref canAffectFocus;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_HandleIMGUIEvent_Internal_Boolean_Event_Action_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0000DEF8 File Offset: 0x0000C0F8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 623327, RefRangeEnd = 623330, XrefRangeStart = 623286, XrefRangeEnd = 623327, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool HandleIMGUIEvent(Event e, Matrix4x4 worldTransform, Rect clippingRect, Action onGUIHandler, bool canAffectFocus)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref worldTransform;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref clippingRect;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(onGUIHandler);
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref canAffectFocus;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_HandleIMGUIEvent_Private_Boolean_Event_Matrix4x4_Rect_Action_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0000DFB0 File Offset: 0x0000C1B0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623330, XrefRangeEnd = 623381, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void ExecuteDefaultAction(EventBase evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMGUIContainer.NativeMethodInfoPtr_ExecuteDefaultAction_Protected_Virtual_Void_EventBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0000E014 File Offset: 0x0000C214
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623381, XrefRangeEnd = 623403, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetFoldoutDepthClass()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_SetFoldoutDepthClass_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0000E058 File Offset: 0x0000C258
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623403, XrefRangeEnd = 623432, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMGUIContainer.NativeMethodInfoPtr_DoMeasure_FamOrAssem_Virtual_Vector2_Single_MeasureMode_Single_MeasureMode_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0000E100 File Offset: 0x0000C300
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623432, XrefRangeEnd = 623436, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Rect GetCurrentClipRect()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_GetCurrentClipRect_Private_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0000E150 File Offset: 0x0000C350
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623436, XrefRangeEnd = 623444, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void GetCurrentTransformAndClip(IMGUIContainer container, Event evt, out Matrix4x4 transform, out Rect clipRect)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(container);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(evt);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &transform;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &clipRect;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_GetCurrentTransformAndClip_Private_Static_Void_IMGUIContainer_Event_byref_Matrix4x4_byref_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0000E1DC File Offset: 0x0000C3DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623444, XrefRangeEnd = 623448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0000E220 File Offset: 0x0000C420
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623448, XrefRangeEnd = 623449, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposeManaged)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposeManaged;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMGUIContainer.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0000E280 File Offset: 0x0000C480
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623449, XrefRangeEnd = 623450, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void _DoOnGUI_b__56_0()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.NativeMethodInfoPtr__DoOnGUI_b__56_0_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0000E2C4 File Offset: 0x0000C4C4
		// Note: this type is marked as 'beforefieldinit'.
		static IMGUIContainer()
		{
			Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IMGUIContainer");
			IMGUIContainer.NativeFieldInfoPtr_m_OnGUIHandler = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, "m_OnGUIHandler");
			IMGUIContainer.NativeFieldInfoPtr_m_ObjectGUIState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, "m_ObjectGUIState");
			IMGUIContainer.NativeFieldInfoPtr_useOwnerObjectGUIState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, "useOwnerObjectGUIState");
			IMGUIContainer.NativeFieldInfoPtr_field_Private_Rect_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, "<lastWorldClip>k__BackingField");
			IMGUIContainer.NativeFieldInfoPtr_m_CullingEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, "m_CullingEnabled");
			IMGUIContainer.NativeFieldInfoPtr_m_IsFocusDelegated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, "m_IsFocusDelegated");
			IMGUIContainer.NativeFieldInfoPtr_m_RefreshCachedLayout = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, "m_RefreshCachedLayout");
			IMGUIContainer.NativeFieldInfoPtr_m_Cache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, "m_Cache");
			IMGUIContainer.NativeFieldInfoPtr_m_CachedClippingRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, "m_CachedClippingRect");
			IMGUIContainer.NativeFieldInfoPtr_m_CachedTransform = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, "m_CachedTransform");
			IMGUIContainer.NativeFieldInfoPtr_field_Private_ContextType_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, "<contextType>k__BackingField");
			IMGUIContainer.NativeFieldInfoPtr_lostFocus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, "lostFocus");
			IMGUIContainer.NativeFieldInfoPtr_receivedFocus = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, "receivedFocus");
			IMGUIContainer.NativeFieldInfoPtr_focusChangeDirection = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, "focusChangeDirection");
			IMGUIContainer.NativeFieldInfoPtr_hasFocusableControls = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, "hasFocusableControls");
			IMGUIContainer.NativeFieldInfoPtr_newKeyboardFocusControlID = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, "newKeyboardFocusControlID");
			IMGUIContainer.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, "<focusOnlyIfHasFocusableControls>k__BackingField");
			IMGUIContainer.NativeFieldInfoPtr_ussClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, "ussClassName");
			IMGUIContainer.NativeFieldInfoPtr_ussFoldoutChildDepthClassName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, "ussFoldoutChildDepthClassName");
			IMGUIContainer.NativeFieldInfoPtr_ussFoldoutChildDepthClassNames = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, "ussFoldoutChildDepthClassNames");
			IMGUIContainer.NativeFieldInfoPtr_m_GUIGlobals = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, "m_GUIGlobals");
			IMGUIContainer.NativeFieldInfoPtr_k_OnGUIMarker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, "k_OnGUIMarker");
			IMGUIContainer.NativeFieldInfoPtr_k_ImmediateCallbackMarker = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, "k_ImmediateCallbackMarker");
			IMGUIContainer.NativeFieldInfoPtr_s_DefaultMeasureEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, "s_DefaultMeasureEvent");
			IMGUIContainer.NativeFieldInfoPtr_s_MeasureEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, "s_MeasureEvent");
			IMGUIContainer.NativeFieldInfoPtr_s_CurrentEvent = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, "s_CurrentEvent");
			IMGUIContainer.NativeMethodInfoPtr_get_onGUIHandler_Public_get_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663566);
			IMGUIContainer.NativeMethodInfoPtr_set_onGUIHandler_Public_set_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663567);
			IMGUIContainer.NativeMethodInfoPtr_get_guiState_Internal_get_ObjectGUIState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663568);
			IMGUIContainer.NativeMethodInfoPtr_get_lastWorldClip_Internal_get_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663569);
			IMGUIContainer.NativeMethodInfoPtr_set_lastWorldClip_Internal_set_Void_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663570);
			IMGUIContainer.NativeMethodInfoPtr_get_cullingEnabled_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663571);
			IMGUIContainer.NativeMethodInfoPtr_get_cache_Private_get_LayoutCache_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663572);
			IMGUIContainer.NativeMethodInfoPtr_get_layoutMeasuredWidth_Private_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663573);
			IMGUIContainer.NativeMethodInfoPtr_get_layoutMeasuredHeight_Private_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663574);
			IMGUIContainer.NativeMethodInfoPtr_get_contextType_Public_get_ContextType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663575);
			IMGUIContainer.NativeMethodInfoPtr_set_contextType_Public_set_Void_ContextType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663576);
			IMGUIContainer.NativeMethodInfoPtr_get_focusOnlyIfHasFocusableControls_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663577);
			IMGUIContainer.NativeMethodInfoPtr_get_canGrabFocus_Public_Virtual_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663578);
			IMGUIContainer.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663580);
			IMGUIContainer.NativeMethodInfoPtr__ctor_Public_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663581);
			IMGUIContainer.NativeMethodInfoPtr_OnGenerateVisualContent_Private_Void_MeshGenerationContext_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663582);
			IMGUIContainer.NativeMethodInfoPtr_SaveGlobals_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663583);
			IMGUIContainer.NativeMethodInfoPtr_RestoreGlobals_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663584);
			IMGUIContainer.NativeMethodInfoPtr_DoOnGUI_Private_Void_Event_Matrix4x4_Rect_Boolean_Rect_Action_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663585);
			IMGUIContainer.NativeMethodInfoPtr_MarkDirtyLayout_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663586);
			IMGUIContainer.NativeMethodInfoPtr_HandleEvent_Public_Virtual_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663587);
			IMGUIContainer.NativeMethodInfoPtr_DoIMGUIRepaint_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663588);
			IMGUIContainer.NativeMethodInfoPtr_SendEventToIMGUI_Internal_Boolean_EventBase_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663589);
			IMGUIContainer.NativeMethodInfoPtr_SendEventToIMGUIRaw_Private_Boolean_EventBase_Boolean_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663590);
			IMGUIContainer.NativeMethodInfoPtr_VerifyBounds_Private_Boolean_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663591);
			IMGUIContainer.NativeMethodInfoPtr_IsContainerCapturingTheMouse_Private_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663592);
			IMGUIContainer.NativeMethodInfoPtr_IsLocalEvent_Private_Boolean_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663593);
			IMGUIContainer.NativeMethodInfoPtr_IsEventInsideLocalWindow_Private_Boolean_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663594);
			IMGUIContainer.NativeMethodInfoPtr_IsDockAreaMouseUp_Private_Static_Boolean_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663595);
			IMGUIContainer.NativeMethodInfoPtr_HandleIMGUIEvent_Private_Boolean_Event_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663596);
			IMGUIContainer.NativeMethodInfoPtr_HandleIMGUIEvent_Internal_Boolean_Event_Action_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663597);
			IMGUIContainer.NativeMethodInfoPtr_HandleIMGUIEvent_Private_Boolean_Event_Matrix4x4_Rect_Action_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663598);
			IMGUIContainer.NativeMethodInfoPtr_ExecuteDefaultAction_Protected_Virtual_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663599);
			IMGUIContainer.NativeMethodInfoPtr_SetFoldoutDepthClass_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663600);
			IMGUIContainer.NativeMethodInfoPtr_DoMeasure_FamOrAssem_Virtual_Vector2_Single_MeasureMode_Single_MeasureMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663601);
			IMGUIContainer.NativeMethodInfoPtr_GetCurrentClipRect_Private_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663602);
			IMGUIContainer.NativeMethodInfoPtr_GetCurrentTransformAndClip_Private_Static_Void_IMGUIContainer_Event_byref_Matrix4x4_byref_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663603);
			IMGUIContainer.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663604);
			IMGUIContainer.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663605);
			IMGUIContainer.NativeMethodInfoPtr__DoOnGUI_b__56_0_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, 100663606);
		}

		// Token: 0x060002AB RID: 683 RVA: 0x00003CDC File Offset: 0x00001EDC
		public IMGUIContainer(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060002AC RID: 684 RVA: 0x0000E814 File Offset: 0x0000CA14
		// (set) Token: 0x060002AD RID: 685 RVA: 0x0000E848 File Offset: 0x0000CA48
		public unsafe Action m_OnGUIHandler
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_m_OnGUIHandler);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_m_OnGUIHandler), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060002AE RID: 686 RVA: 0x0000E870 File Offset: 0x0000CA70
		// (set) Token: 0x060002AF RID: 687 RVA: 0x0000E8A4 File Offset: 0x0000CAA4
		public unsafe ObjectGUIState m_ObjectGUIState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_m_ObjectGUIState);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObjectGUIState>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_m_ObjectGUIState), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060002B0 RID: 688 RVA: 0x0000E8CC File Offset: 0x0000CACC
		// (set) Token: 0x060002B1 RID: 689 RVA: 0x0000E8F4 File Offset: 0x0000CAF4
		public unsafe bool useOwnerObjectGUIState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_useOwnerObjectGUIState);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_useOwnerObjectGUIState)) = value;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x0000E918 File Offset: 0x0000CB18
		// (set) Token: 0x060002B3 RID: 691 RVA: 0x0000E940 File Offset: 0x0000CB40
		public unsafe Rect field_Private_Rect_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_field_Private_Rect_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_field_Private_Rect_0)) = value;
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060002B4 RID: 692 RVA: 0x0000E964 File Offset: 0x0000CB64
		// (set) Token: 0x060002B5 RID: 693 RVA: 0x0000E98C File Offset: 0x0000CB8C
		public unsafe bool m_CullingEnabled
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_m_CullingEnabled);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_m_CullingEnabled)) = value;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060002B6 RID: 694 RVA: 0x0000E9B0 File Offset: 0x0000CBB0
		// (set) Token: 0x060002B7 RID: 695 RVA: 0x0000E9D8 File Offset: 0x0000CBD8
		public unsafe bool m_IsFocusDelegated
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_m_IsFocusDelegated);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_m_IsFocusDelegated)) = value;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060002B8 RID: 696 RVA: 0x0000E9FC File Offset: 0x0000CBFC
		// (set) Token: 0x060002B9 RID: 697 RVA: 0x0000EA24 File Offset: 0x0000CC24
		public unsafe bool m_RefreshCachedLayout
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_m_RefreshCachedLayout);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_m_RefreshCachedLayout)) = value;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x060002BA RID: 698 RVA: 0x0000EA48 File Offset: 0x0000CC48
		// (set) Token: 0x060002BB RID: 699 RVA: 0x0000EA7C File Offset: 0x0000CC7C
		public unsafe GUILayoutUtility.LayoutCache m_Cache
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_m_Cache);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GUILayoutUtility.LayoutCache>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_m_Cache), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x060002BC RID: 700 RVA: 0x0000EAA4 File Offset: 0x0000CCA4
		// (set) Token: 0x060002BD RID: 701 RVA: 0x0000EACC File Offset: 0x0000CCCC
		public unsafe Rect m_CachedClippingRect
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_m_CachedClippingRect);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_m_CachedClippingRect)) = value;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x060002BE RID: 702 RVA: 0x0000EAF0 File Offset: 0x0000CCF0
		// (set) Token: 0x060002BF RID: 703 RVA: 0x0000EB18 File Offset: 0x0000CD18
		public unsafe Matrix4x4 m_CachedTransform
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_m_CachedTransform);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_m_CachedTransform)) = value;
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x0000EB3C File Offset: 0x0000CD3C
		// (set) Token: 0x060002C1 RID: 705 RVA: 0x0000EB64 File Offset: 0x0000CD64
		public unsafe ContextType field_Private_ContextType_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_field_Private_ContextType_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_field_Private_ContextType_0)) = value;
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x0000EB88 File Offset: 0x0000CD88
		// (set) Token: 0x060002C3 RID: 707 RVA: 0x0000EBB0 File Offset: 0x0000CDB0
		public unsafe bool lostFocus
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_lostFocus);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_lostFocus)) = value;
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x0000EBD4 File Offset: 0x0000CDD4
		// (set) Token: 0x060002C5 RID: 709 RVA: 0x0000EBFC File Offset: 0x0000CDFC
		public unsafe bool receivedFocus
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_receivedFocus);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_receivedFocus)) = value;
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x0000EC20 File Offset: 0x0000CE20
		// (set) Token: 0x060002C7 RID: 711 RVA: 0x0000EC54 File Offset: 0x0000CE54
		public unsafe FocusChangeDirection focusChangeDirection
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_focusChangeDirection);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<FocusChangeDirection>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_focusChangeDirection), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x0000EC7C File Offset: 0x0000CE7C
		// (set) Token: 0x060002C9 RID: 713 RVA: 0x0000ECA4 File Offset: 0x0000CEA4
		public unsafe bool hasFocusableControls
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_hasFocusableControls);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_hasFocusableControls)) = value;
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x060002CA RID: 714 RVA: 0x0000ECC8 File Offset: 0x0000CEC8
		// (set) Token: 0x060002CB RID: 715 RVA: 0x0000ECF0 File Offset: 0x0000CEF0
		public unsafe int newKeyboardFocusControlID
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_newKeyboardFocusControlID);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_newKeyboardFocusControlID)) = value;
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x060002CC RID: 716 RVA: 0x0000ED14 File Offset: 0x0000CF14
		// (set) Token: 0x060002CD RID: 717 RVA: 0x0000ED3C File Offset: 0x0000CF3C
		public new unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060002CE RID: 718 RVA: 0x0000ED60 File Offset: 0x0000CF60
		// (set) Token: 0x060002CF RID: 719 RVA: 0x0000ED80 File Offset: 0x0000CF80
		public unsafe static string ussClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(IMGUIContainer.NativeFieldInfoPtr_ussClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(IMGUIContainer.NativeFieldInfoPtr_ussClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060002D0 RID: 720 RVA: 0x0000ED98 File Offset: 0x0000CF98
		// (set) Token: 0x060002D1 RID: 721 RVA: 0x0000EDB8 File Offset: 0x0000CFB8
		public unsafe static string ussFoldoutChildDepthClassName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(IMGUIContainer.NativeFieldInfoPtr_ussFoldoutChildDepthClassName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(IMGUIContainer.NativeFieldInfoPtr_ussFoldoutChildDepthClassName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060002D2 RID: 722 RVA: 0x0000EDD0 File Offset: 0x0000CFD0
		// (set) Token: 0x060002D3 RID: 723 RVA: 0x0000EDFB File Offset: 0x0000CFFB
		public unsafe static List<string> ussFoldoutChildDepthClassNames
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(IMGUIContainer.NativeFieldInfoPtr_ussFoldoutChildDepthClassNames, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(IMGUIContainer.NativeFieldInfoPtr_ussFoldoutChildDepthClassNames, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x060002D4 RID: 724 RVA: 0x0000EE10 File Offset: 0x0000D010
		// (set) Token: 0x060002D5 RID: 725 RVA: 0x0000EE38 File Offset: 0x0000D038
		public unsafe IMGUIContainer.GUIGlobals m_GUIGlobals
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_m_GUIGlobals);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(IMGUIContainer.NativeFieldInfoPtr_m_GUIGlobals)) = value;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060002D6 RID: 726 RVA: 0x0000EE5C File Offset: 0x0000D05C
		// (set) Token: 0x060002D7 RID: 727 RVA: 0x0000EE7A File Offset: 0x0000D07A
		public unsafe static ProfilerMarker k_OnGUIMarker
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(IMGUIContainer.NativeFieldInfoPtr_k_OnGUIMarker, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(IMGUIContainer.NativeFieldInfoPtr_k_OnGUIMarker, (void*)(&value));
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060002D8 RID: 728 RVA: 0x0000EE8C File Offset: 0x0000D08C
		// (set) Token: 0x060002D9 RID: 729 RVA: 0x0000EEAA File Offset: 0x0000D0AA
		public unsafe static ProfilerMarker k_ImmediateCallbackMarker
		{
			get
			{
				ProfilerMarker profilerMarker;
				IL2CPP.il2cpp_field_static_get_value(IMGUIContainer.NativeFieldInfoPtr_k_ImmediateCallbackMarker, (void*)(&profilerMarker));
				return profilerMarker;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(IMGUIContainer.NativeFieldInfoPtr_k_ImmediateCallbackMarker, (void*)(&value));
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060002DA RID: 730 RVA: 0x0000EEBC File Offset: 0x0000D0BC
		// (set) Token: 0x060002DB RID: 731 RVA: 0x0000EEE7 File Offset: 0x0000D0E7
		public unsafe static Event s_DefaultMeasureEvent
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(IMGUIContainer.NativeFieldInfoPtr_s_DefaultMeasureEvent, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Event>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(IMGUIContainer.NativeFieldInfoPtr_s_DefaultMeasureEvent, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060002DC RID: 732 RVA: 0x0000EEFC File Offset: 0x0000D0FC
		// (set) Token: 0x060002DD RID: 733 RVA: 0x0000EF27 File Offset: 0x0000D127
		public unsafe static Event s_MeasureEvent
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(IMGUIContainer.NativeFieldInfoPtr_s_MeasureEvent, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Event>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(IMGUIContainer.NativeFieldInfoPtr_s_MeasureEvent, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060002DE RID: 734 RVA: 0x0000EF3C File Offset: 0x0000D13C
		// (set) Token: 0x060002DF RID: 735 RVA: 0x0000EF67 File Offset: 0x0000D167
		public unsafe static Event s_CurrentEvent
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(IMGUIContainer.NativeFieldInfoPtr_s_CurrentEvent, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Event>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(IMGUIContainer.NativeFieldInfoPtr_s_CurrentEvent, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000199 RID: 409
		private static readonly IntPtr NativeFieldInfoPtr_m_OnGUIHandler;

		// Token: 0x0400019A RID: 410
		private static readonly IntPtr NativeFieldInfoPtr_m_ObjectGUIState;

		// Token: 0x0400019B RID: 411
		private static readonly IntPtr NativeFieldInfoPtr_useOwnerObjectGUIState;

		// Token: 0x0400019C RID: 412
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Rect_0;

		// Token: 0x0400019D RID: 413
		private static readonly IntPtr NativeFieldInfoPtr_m_CullingEnabled;

		// Token: 0x0400019E RID: 414
		private static readonly IntPtr NativeFieldInfoPtr_m_IsFocusDelegated;

		// Token: 0x0400019F RID: 415
		private static readonly IntPtr NativeFieldInfoPtr_m_RefreshCachedLayout;

		// Token: 0x040001A0 RID: 416
		private static readonly IntPtr NativeFieldInfoPtr_m_Cache;

		// Token: 0x040001A1 RID: 417
		private static readonly IntPtr NativeFieldInfoPtr_m_CachedClippingRect;

		// Token: 0x040001A2 RID: 418
		private static readonly IntPtr NativeFieldInfoPtr_m_CachedTransform;

		// Token: 0x040001A3 RID: 419
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ContextType_0;

		// Token: 0x040001A4 RID: 420
		private static readonly IntPtr NativeFieldInfoPtr_lostFocus;

		// Token: 0x040001A5 RID: 421
		private static readonly IntPtr NativeFieldInfoPtr_receivedFocus;

		// Token: 0x040001A6 RID: 422
		private static readonly IntPtr NativeFieldInfoPtr_focusChangeDirection;

		// Token: 0x040001A7 RID: 423
		private static readonly IntPtr NativeFieldInfoPtr_hasFocusableControls;

		// Token: 0x040001A8 RID: 424
		private static readonly IntPtr NativeFieldInfoPtr_newKeyboardFocusControlID;

		// Token: 0x040001A9 RID: 425
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x040001AA RID: 426
		private static readonly IntPtr NativeFieldInfoPtr_ussClassName;

		// Token: 0x040001AB RID: 427
		private static readonly IntPtr NativeFieldInfoPtr_ussFoldoutChildDepthClassName;

		// Token: 0x040001AC RID: 428
		private static readonly IntPtr NativeFieldInfoPtr_ussFoldoutChildDepthClassNames;

		// Token: 0x040001AD RID: 429
		private static readonly IntPtr NativeFieldInfoPtr_m_GUIGlobals;

		// Token: 0x040001AE RID: 430
		private static readonly IntPtr NativeFieldInfoPtr_k_OnGUIMarker;

		// Token: 0x040001AF RID: 431
		private static readonly IntPtr NativeFieldInfoPtr_k_ImmediateCallbackMarker;

		// Token: 0x040001B0 RID: 432
		private static readonly IntPtr NativeFieldInfoPtr_s_DefaultMeasureEvent;

		// Token: 0x040001B1 RID: 433
		private static readonly IntPtr NativeFieldInfoPtr_s_MeasureEvent;

		// Token: 0x040001B2 RID: 434
		private static readonly IntPtr NativeFieldInfoPtr_s_CurrentEvent;

		// Token: 0x040001B3 RID: 435
		private static readonly IntPtr NativeMethodInfoPtr_get_onGUIHandler_Public_get_Action_0;

		// Token: 0x040001B4 RID: 436
		private static readonly IntPtr NativeMethodInfoPtr_set_onGUIHandler_Public_set_Void_Action_0;

		// Token: 0x040001B5 RID: 437
		private static readonly IntPtr NativeMethodInfoPtr_get_guiState_Internal_get_ObjectGUIState_0;

		// Token: 0x040001B6 RID: 438
		private static readonly IntPtr NativeMethodInfoPtr_get_lastWorldClip_Internal_get_Rect_0;

		// Token: 0x040001B7 RID: 439
		private static readonly IntPtr NativeMethodInfoPtr_set_lastWorldClip_Internal_set_Void_Rect_0;

		// Token: 0x040001B8 RID: 440
		private static readonly IntPtr NativeMethodInfoPtr_get_cullingEnabled_Public_get_Boolean_0;

		// Token: 0x040001B9 RID: 441
		private static readonly IntPtr NativeMethodInfoPtr_get_cache_Private_get_LayoutCache_0;

		// Token: 0x040001BA RID: 442
		private static readonly IntPtr NativeMethodInfoPtr_get_layoutMeasuredWidth_Private_get_Single_0;

		// Token: 0x040001BB RID: 443
		private static readonly IntPtr NativeMethodInfoPtr_get_layoutMeasuredHeight_Private_get_Single_0;

		// Token: 0x040001BC RID: 444
		private static readonly IntPtr NativeMethodInfoPtr_get_contextType_Public_get_ContextType_0;

		// Token: 0x040001BD RID: 445
		private static readonly IntPtr NativeMethodInfoPtr_set_contextType_Public_set_Void_ContextType_0;

		// Token: 0x040001BE RID: 446
		private static readonly IntPtr NativeMethodInfoPtr_get_focusOnlyIfHasFocusableControls_Internal_get_Boolean_0;

		// Token: 0x040001BF RID: 447
		private static readonly IntPtr NativeMethodInfoPtr_get_canGrabFocus_Public_Virtual_get_Boolean_0;

		// Token: 0x040001C0 RID: 448
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040001C1 RID: 449
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Action_0;

		// Token: 0x040001C2 RID: 450
		private static readonly IntPtr NativeMethodInfoPtr_OnGenerateVisualContent_Private_Void_MeshGenerationContext_0;

		// Token: 0x040001C3 RID: 451
		private static readonly IntPtr NativeMethodInfoPtr_SaveGlobals_Private_Void_0;

		// Token: 0x040001C4 RID: 452
		private static readonly IntPtr NativeMethodInfoPtr_RestoreGlobals_Private_Void_0;

		// Token: 0x040001C5 RID: 453
		private static readonly IntPtr NativeMethodInfoPtr_DoOnGUI_Private_Void_Event_Matrix4x4_Rect_Boolean_Rect_Action_Boolean_0;

		// Token: 0x040001C6 RID: 454
		private static readonly IntPtr NativeMethodInfoPtr_MarkDirtyLayout_Public_Void_0;

		// Token: 0x040001C7 RID: 455
		private static readonly IntPtr NativeMethodInfoPtr_HandleEvent_Public_Virtual_Void_EventBase_0;

		// Token: 0x040001C8 RID: 456
		private static readonly IntPtr NativeMethodInfoPtr_DoIMGUIRepaint_Private_Void_0;

		// Token: 0x040001C9 RID: 457
		private static readonly IntPtr NativeMethodInfoPtr_SendEventToIMGUI_Internal_Boolean_EventBase_Boolean_Boolean_0;

		// Token: 0x040001CA RID: 458
		private static readonly IntPtr NativeMethodInfoPtr_SendEventToIMGUIRaw_Private_Boolean_EventBase_Boolean_Boolean_0;

		// Token: 0x040001CB RID: 459
		private static readonly IntPtr NativeMethodInfoPtr_VerifyBounds_Private_Boolean_EventBase_0;

		// Token: 0x040001CC RID: 460
		private static readonly IntPtr NativeMethodInfoPtr_IsContainerCapturingTheMouse_Private_Boolean_0;

		// Token: 0x040001CD RID: 461
		private static readonly IntPtr NativeMethodInfoPtr_IsLocalEvent_Private_Boolean_EventBase_0;

		// Token: 0x040001CE RID: 462
		private static readonly IntPtr NativeMethodInfoPtr_IsEventInsideLocalWindow_Private_Boolean_EventBase_0;

		// Token: 0x040001CF RID: 463
		private static readonly IntPtr NativeMethodInfoPtr_IsDockAreaMouseUp_Private_Static_Boolean_EventBase_0;

		// Token: 0x040001D0 RID: 464
		private static readonly IntPtr NativeMethodInfoPtr_HandleIMGUIEvent_Private_Boolean_Event_Boolean_0;

		// Token: 0x040001D1 RID: 465
		private static readonly IntPtr NativeMethodInfoPtr_HandleIMGUIEvent_Internal_Boolean_Event_Action_Boolean_0;

		// Token: 0x040001D2 RID: 466
		private static readonly IntPtr NativeMethodInfoPtr_HandleIMGUIEvent_Private_Boolean_Event_Matrix4x4_Rect_Action_Boolean_0;

		// Token: 0x040001D3 RID: 467
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteDefaultAction_Protected_Virtual_Void_EventBase_0;

		// Token: 0x040001D4 RID: 468
		private static readonly IntPtr NativeMethodInfoPtr_SetFoldoutDepthClass_Private_Void_0;

		// Token: 0x040001D5 RID: 469
		private static readonly IntPtr NativeMethodInfoPtr_DoMeasure_FamOrAssem_Virtual_Vector2_Single_MeasureMode_Single_MeasureMode_0;

		// Token: 0x040001D6 RID: 470
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentClipRect_Private_Rect_0;

		// Token: 0x040001D7 RID: 471
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentTransformAndClip_Private_Static_Void_IMGUIContainer_Event_byref_Matrix4x4_byref_Rect_0;

		// Token: 0x040001D8 RID: 472
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x040001D9 RID: 473
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x040001DA RID: 474
		private static readonly IntPtr NativeMethodInfoPtr__DoOnGUI_b__56_0_Private_Void_0;

		// Token: 0x0200003C RID: 60
		public new class UxmlFactory : UxmlFactory<IMGUIContainer, IMGUIContainer.UxmlTraits>
		{
			// Token: 0x060002E2 RID: 738 RVA: 0x0000EF94 File Offset: 0x0000D194
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 622817, RefRangeEnd = 622818, XrefRangeStart = 622814, XrefRangeEnd = 622817, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlFactory()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IMGUIContainer.UxmlFactory>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002E3 RID: 739 RVA: 0x0000EFDF File Offset: 0x0000D1DF
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlFactory()
			{
				Il2CppClassPointerStore<IMGUIContainer.UxmlFactory>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, "UxmlFactory");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IMGUIContainer.UxmlFactory>.NativeClassPtr);
				IMGUIContainer.UxmlFactory.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer.UxmlFactory>.NativeClassPtr, 100663607);
			}

			// Token: 0x060002E4 RID: 740 RVA: 0x0000F013 File Offset: 0x0000D213
			public UxmlFactory(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040001DB RID: 475
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x0200003D RID: 61
		public new class UxmlTraits : VisualElement.UxmlTraits
		{
			// Token: 0x060002E5 RID: 741 RVA: 0x0000F01C File Offset: 0x0000D21C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 622818, XrefRangeEnd = 622821, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UxmlTraits()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IMGUIContainer.UxmlTraits>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIContainer.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002E6 RID: 742 RVA: 0x0000F067 File Offset: 0x0000D267
			// Note: this type is marked as 'beforefieldinit'.
			static UxmlTraits()
			{
				Il2CppClassPointerStore<IMGUIContainer.UxmlTraits>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, "UxmlTraits");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IMGUIContainer.UxmlTraits>.NativeClassPtr);
				IMGUIContainer.UxmlTraits.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIContainer.UxmlTraits>.NativeClassPtr, 100663608);
			}

			// Token: 0x060002E7 RID: 743 RVA: 0x00003F6B File Offset: 0x0000216B
			public UxmlTraits(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x040001DC RID: 476
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0200003E RID: 62
			public sealed class <get_uxmlChildElementsDescription>d__2
			{
			}
		}

		// Token: 0x0200003F RID: 63
		[StructLayout(2)]
		public struct GUIGlobals
		{
			// Token: 0x060002E8 RID: 744 RVA: 0x0000F09C File Offset: 0x0000D29C
			// Note: this type is marked as 'beforefieldinit'.
			static GUIGlobals()
			{
				Il2CppClassPointerStore<IMGUIContainer.GUIGlobals>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<IMGUIContainer>.NativeClassPtr, "GUIGlobals");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IMGUIContainer.GUIGlobals>.NativeClassPtr);
				IMGUIContainer.GUIGlobals.NativeFieldInfoPtr_matrix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer.GUIGlobals>.NativeClassPtr, "matrix");
				IMGUIContainer.GUIGlobals.NativeFieldInfoPtr_color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer.GUIGlobals>.NativeClassPtr, "color");
				IMGUIContainer.GUIGlobals.NativeFieldInfoPtr_contentColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer.GUIGlobals>.NativeClassPtr, "contentColor");
				IMGUIContainer.GUIGlobals.NativeFieldInfoPtr_backgroundColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer.GUIGlobals>.NativeClassPtr, "backgroundColor");
				IMGUIContainer.GUIGlobals.NativeFieldInfoPtr_enabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer.GUIGlobals>.NativeClassPtr, "enabled");
				IMGUIContainer.GUIGlobals.NativeFieldInfoPtr_changed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer.GUIGlobals>.NativeClassPtr, "changed");
				IMGUIContainer.GUIGlobals.NativeFieldInfoPtr_displayIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<IMGUIContainer.GUIGlobals>.NativeClassPtr, "displayIndex");
			}

			// Token: 0x060002E9 RID: 745 RVA: 0x0000F153 File Offset: 0x0000D353
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<IMGUIContainer.GUIGlobals>.NativeClassPtr, ref this));
			}

			// Token: 0x040001DD RID: 477
			private static readonly IntPtr NativeFieldInfoPtr_matrix;

			// Token: 0x040001DE RID: 478
			private static readonly IntPtr NativeFieldInfoPtr_color;

			// Token: 0x040001DF RID: 479
			private static readonly IntPtr NativeFieldInfoPtr_contentColor;

			// Token: 0x040001E0 RID: 480
			private static readonly IntPtr NativeFieldInfoPtr_backgroundColor;

			// Token: 0x040001E1 RID: 481
			private static readonly IntPtr NativeFieldInfoPtr_enabled;

			// Token: 0x040001E2 RID: 482
			private static readonly IntPtr NativeFieldInfoPtr_changed;

			// Token: 0x040001E3 RID: 483
			private static readonly IntPtr NativeFieldInfoPtr_displayIndex;

			// Token: 0x040001E4 RID: 484
			[FieldOffset(0)]
			public Matrix4x4 matrix;

			// Token: 0x040001E5 RID: 485
			[FieldOffset(64)]
			public Color color;

			// Token: 0x040001E6 RID: 486
			[FieldOffset(80)]
			public Color contentColor;

			// Token: 0x040001E7 RID: 487
			[FieldOffset(96)]
			public Color backgroundColor;

			// Token: 0x040001E8 RID: 488
			[FieldOffset(112)]
			[MarshalAs(4)]
			public bool enabled;

			// Token: 0x040001E9 RID: 489
			[FieldOffset(113)]
			[MarshalAs(4)]
			public bool changed;

			// Token: 0x040001EA RID: 490
			[FieldOffset(116)]
			public int displayIndex;
		}
	}
}
