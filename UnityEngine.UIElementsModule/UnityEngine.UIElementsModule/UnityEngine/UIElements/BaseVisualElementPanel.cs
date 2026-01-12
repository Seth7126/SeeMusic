using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using UnityEngine.Yoga;

namespace UnityEngine.UIElements
{
	// Token: 0x02000058 RID: 88
	public class BaseVisualElementPanel : Object
	{
		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000372 RID: 882 RVA: 0x00011690 File Offset: 0x0000F890
		// (set) Token: 0x06000373 RID: 883 RVA: 0x000116EC File Offset: 0x0000F8EC
		public unsafe virtual EventInterests IMGUIEventInterests
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_get_IMGUIEventInterests_Public_Abstract_Virtual_New_get_EventInterests_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_set_IMGUIEventInterests_Public_Abstract_Virtual_New_set_Void_EventInterests_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x06000374 RID: 884 RVA: 0x0001174C File Offset: 0x0000F94C
		// (set) Token: 0x06000375 RID: 885 RVA: 0x000117B0 File Offset: 0x0000F9B0
		public unsafe virtual ScriptableObject ownerObject
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_get_ownerObject_Public_Abstract_Virtual_New_get_ScriptableObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ScriptableObject>(intPtr3) : null;
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_set_ownerObject_Protected_Abstract_Virtual_New_set_Void_ScriptableObject_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000376 RID: 886 RVA: 0x00011814 File Offset: 0x0000FA14
		public unsafe virtual SavePersistentViewData saveViewData
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_get_saveViewData_Public_Abstract_Virtual_New_get_SavePersistentViewData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<SavePersistentViewData>(intPtr3) : null;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000377 RID: 887 RVA: 0x00011878 File Offset: 0x0000FA78
		public unsafe virtual GetViewDataDictionary getViewDataDictionary
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_get_getViewDataDictionary_Public_Abstract_Virtual_New_get_GetViewDataDictionary_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GetViewDataDictionary>(intPtr3) : null;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000378 RID: 888 RVA: 0x000118DC File Offset: 0x0000FADC
		// (set) Token: 0x06000379 RID: 889 RVA: 0x00011938 File Offset: 0x0000FB38
		public unsafe virtual int IMGUIContainersCount
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_get_IMGUIContainersCount_Public_Abstract_Virtual_New_get_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_set_IMGUIContainersCount_Public_Abstract_Virtual_New_set_Void_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x0600037A RID: 890 RVA: 0x00011998 File Offset: 0x0000FB98
		// (set) Token: 0x0600037B RID: 891 RVA: 0x000119FC File Offset: 0x0000FBFC
		public unsafe virtual FocusController focusController
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_get_focusController_Public_Abstract_Virtual_New_get_FocusController_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<FocusController>(intPtr3) : null;
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_set_focusController_Public_Abstract_Virtual_New_set_Void_FocusController_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x0600037C RID: 892 RVA: 0x00011A60 File Offset: 0x0000FC60
		public unsafe virtual IMGUIContainer rootIMGUIContainer
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_get_rootIMGUIContainer_Public_Abstract_Virtual_New_get_IMGUIContainer_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMGUIContainer>(intPtr3) : null;
			}
		}

		// Token: 0x0600037D RID: 893 RVA: 0x00011AC4 File Offset: 0x0000FCC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623838, XrefRangeEnd = 623843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_panelDisposed(Action<BaseVisualElementPanel> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_add_panelDisposed_Internal_add_Void_Action_1_BaseVisualElementPanel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600037E RID: 894 RVA: 0x00011B20 File Offset: 0x0000FD20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623843, XrefRangeEnd = 623848, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_panelDisposed(Action<BaseVisualElementPanel> value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_remove_panelDisposed_Internal_rem_Void_Action_1_BaseVisualElementPanel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00011B7C File Offset: 0x0000FD7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623848, XrefRangeEnd = 623865, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BaseVisualElementPanel()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000380 RID: 896 RVA: 0x00011BC8 File Offset: 0x0000FDC8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 623869, RefRangeEnd = 623870, XrefRangeStart = 623865, XrefRangeEnd = 623869, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00011C0C File Offset: 0x0000FE0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623870, XrefRangeEnd = 623884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000382 RID: 898 RVA: 0x00011C6C File Offset: 0x0000FE6C
		[CallerCount(0)]
		public unsafe virtual void Repaint(Event e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_Repaint_Public_Abstract_Virtual_New_Void_Event_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00011CD0 File Offset: 0x0000FED0
		[CallerCount(0)]
		public unsafe virtual void ValidateLayout()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_ValidateLayout_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00011D20 File Offset: 0x0000FF20
		[CallerCount(0)]
		public unsafe virtual void UpdateAnimations()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_UpdateAnimations_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000385 RID: 901 RVA: 0x00011D70 File Offset: 0x0000FF70
		[CallerCount(0)]
		public unsafe virtual void UpdateBindings()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_UpdateBindings_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000386 RID: 902 RVA: 0x00011DC0 File Offset: 0x0000FFC0
		[CallerCount(0)]
		public unsafe virtual void ApplyStyles()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_ApplyStyles_Public_Abstract_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000387 RID: 903 RVA: 0x00011E10 File Offset: 0x00010010
		// (set) Token: 0x06000388 RID: 904 RVA: 0x00011E60 File Offset: 0x00010060
		public unsafe float scale
		{
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 623884, RefRangeEnd = 623888, XrefRangeStart = 623884, XrefRangeEnd = 623884, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_get_scale_Internal_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 623892, RefRangeEnd = 623893, XrefRangeStart = 623888, XrefRangeEnd = 623892, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_set_scale_Internal_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x00013EC4 File Offset: 0x000120C4
		// (set) Token: 0x06000389 RID: 905 RVA: 0x00011EB4 File Offset: 0x000100B4
		public unsafe float pixelsPerPoint
		{
			get
			{
				return this.m_PixelsPerPoint;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623893, XrefRangeEnd = 623897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_set_pixelsPerPoint_Internal_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x0600038A RID: 906 RVA: 0x00011F08 File Offset: 0x00010108
		public unsafe float scaledPixelsPerPoint
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 623897, RefRangeEnd = 623905, XrefRangeStart = 623897, XrefRangeEnd = 623897, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_get_scaledPixelsPerPoint_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600038B RID: 907 RVA: 0x00011F58 File Offset: 0x00010158
		// (set) Token: 0x0600038C RID: 908 RVA: 0x00011FA8 File Offset: 0x000101A8
		public unsafe PanelClearSettings clearSettings
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_get_clearSettings_Internal_get_PanelClearSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_set_clearSettings_Internal_set_Void_PanelClearSettings_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600038D RID: 909 RVA: 0x00011FFC File Offset: 0x000101FC
		// (set) Token: 0x0600038E RID: 910 RVA: 0x0001204C File Offset: 0x0001024C
		public unsafe bool duringLayoutPhase
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_get_duringLayoutPhase_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_set_duringLayoutPhase_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600038F RID: 911 RVA: 0x000120A0 File Offset: 0x000102A0
		public unsafe virtual uint version
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_get_version_Internal_Abstract_Virtual_New_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000390 RID: 912 RVA: 0x000120FC File Offset: 0x000102FC
		public unsafe virtual uint hierarchyVersion
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_get_hierarchyVersion_Internal_Abstract_Virtual_New_get_UInt32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00012158 File Offset: 0x00010358
		[CallerCount(0)]
		public unsafe virtual void OnVersionChanged(VisualElement ele, VersionChangeType changeTypeFlag)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ele);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref changeTypeFlag;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_OnVersionChanged_Internal_Abstract_Virtual_New_Void_VisualElement_VersionChangeType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000392 RID: 914 RVA: 0x000121D0 File Offset: 0x000103D0
		// (set) Token: 0x06000393 RID: 915 RVA: 0x00012234 File Offset: 0x00010434
		public unsafe virtual RepaintData repaintData
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_get_repaintData_Internal_Virtual_New_get_RepaintData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<RepaintData>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_set_repaintData_Internal_Virtual_New_set_Void_RepaintData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000394 RID: 916 RVA: 0x00012298 File Offset: 0x00010498
		// (set) Token: 0x06000395 RID: 917 RVA: 0x000122FC File Offset: 0x000104FC
		public unsafe virtual ICursorManager cursorManager
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 54305, RefRangeEnd = 54307, XrefRangeStart = 54305, XrefRangeEnd = 54307, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_get_cursorManager_Internal_Virtual_New_get_ICursorManager_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICursorManager>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_set_cursorManager_Internal_Virtual_New_set_Void_ICursorManager_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000396 RID: 918 RVA: 0x00012360 File Offset: 0x00010560
		// (set) Token: 0x06000397 RID: 919 RVA: 0x000123B8 File Offset: 0x000105B8
		public unsafe virtual ContextualMenuManager contextualMenuManager
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_get_contextualMenuManager_Public_Virtual_Final_New_get_ContextualMenuManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ContextualMenuManager>(intPtr3) : null;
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_set_contextualMenuManager_Internal_set_Void_ContextualMenuManager_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000398 RID: 920 RVA: 0x00012414 File Offset: 0x00010614
		public unsafe virtual VisualElement visualTree
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_get_visualTree_Public_Abstract_Virtual_New_get_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000399 RID: 921 RVA: 0x00012478 File Offset: 0x00010678
		// (set) Token: 0x0600039A RID: 922 RVA: 0x000124DC File Offset: 0x000106DC
		public unsafe virtual EventDispatcher dispatcher
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_get_dispatcher_Public_Abstract_Virtual_New_get_EventDispatcher_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<EventDispatcher>(intPtr3) : null;
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_set_dispatcher_Public_Abstract_Virtual_New_set_Void_EventDispatcher_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600039B RID: 923 RVA: 0x00012540 File Offset: 0x00010740
		[CallerCount(18)]
		[CachedScanResults(RefRangeStart = 623923, RefRangeEnd = 623941, XrefRangeStart = 623905, XrefRangeEnd = 623923, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SendEvent(EventBase e, DispatchMode dispatchMode = DispatchMode.Default)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dispatchMode;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_SendEvent_Internal_Void_EventBase_DispatchMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x0600039C RID: 924 RVA: 0x000125AC File Offset: 0x000107AC
		public unsafe virtual IScheduler scheduler
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_get_scheduler_Internal_Abstract_Virtual_New_get_IScheduler_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IScheduler>(intPtr3) : null;
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x0600039D RID: 925 RVA: 0x00012610 File Offset: 0x00010810
		// (set) Token: 0x0600039E RID: 926 RVA: 0x00012674 File Offset: 0x00010874
		public unsafe virtual IStylePropertyAnimationSystem styleAnimationSystem
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_get_styleAnimationSystem_Internal_Abstract_Virtual_New_get_IStylePropertyAnimationSystem_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IStylePropertyAnimationSystem>(intPtr3) : null;
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_set_styleAnimationSystem_Internal_Abstract_Virtual_New_set_Void_IStylePropertyAnimationSystem_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x0600039F RID: 927 RVA: 0x000126D8 File Offset: 0x000108D8
		// (set) Token: 0x060003A0 RID: 928 RVA: 0x00012734 File Offset: 0x00010934
		public unsafe virtual ContextType contextType
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_get_contextType_Public_Abstract_Virtual_New_get_ContextType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_set_contextType_Protected_Abstract_Virtual_New_set_Void_ContextType_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x00012794 File Offset: 0x00010994
		[CallerCount(0)]
		public unsafe virtual VisualElement Pick(Vector2 point)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref point;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_Pick_Public_Abstract_Virtual_New_VisualElement_Vector2_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00012808 File Offset: 0x00010A08
		[CallerCount(0)]
		public unsafe virtual VisualElement PickAll(Vector2 point, List<VisualElement> picked)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref point;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(picked);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_PickAll_Public_Abstract_Virtual_New_VisualElement_Vector2_List_1_VisualElement_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x060003A3 RID: 931 RVA: 0x00012894 File Offset: 0x00010A94
		// (set) Token: 0x060003A4 RID: 932 RVA: 0x000128E4 File Offset: 0x00010AE4
		public unsafe bool disposed
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_get_disposed_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x00012938 File Offset: 0x00010B38
		[CallerCount(0)]
		public unsafe virtual IVisualTreeUpdater GetUpdater(VisualTreeUpdatePhase phase)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref phase;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_GetUpdater_Internal_Abstract_Virtual_New_IVisualTreeUpdater_VisualTreeUpdatePhase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IVisualTreeUpdater>(intPtr3) : null;
			}
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x000129AC File Offset: 0x00010BAC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 623943, RefRangeEnd = 623948, XrefRangeStart = 623941, XrefRangeEnd = 623943, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualElement GetTopElementUnderPointer(int pointerId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_GetTopElementUnderPointer_Internal_VisualElement_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
			}
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x00012A14 File Offset: 0x00010C14
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 623956, RefRangeEnd = 623959, XrefRangeStart = 623948, XrefRangeEnd = 623956, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe VisualElement RecomputeTopElementUnderPointer(int pointerId, Vector2 pointerPos, EventBase triggerEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointerPos;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(triggerEvent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_RecomputeTopElementUnderPointer_Internal_VisualElement_Int32_Vector2_EventBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<VisualElement>(intPtr3) : null;
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00012AA8 File Offset: 0x00010CA8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 623960, RefRangeEnd = 623963, XrefRangeStart = 623959, XrefRangeEnd = 623960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearCachedElementUnderPointer(int pointerId, EventBase triggerEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(triggerEvent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_ClearCachedElementUnderPointer_Internal_Void_Int32_EventBase_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x00012B14 File Offset: 0x00010D14
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 623965, RefRangeEnd = 623969, XrefRangeStart = 623963, XrefRangeEnd = 623965, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CommitElementUnderPointers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_CommitElementUnderPointers_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x060003AA RID: 938 RVA: 0x00012B58 File Offset: 0x00010D58
		public unsafe virtual Shader standardShader
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_get_standardShader_Internal_Abstract_Virtual_New_get_Shader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr3) : null;
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x060003AB RID: 939 RVA: 0x00012BBC File Offset: 0x00010DBC
		// (set) Token: 0x060003E4 RID: 996 RVA: 0x00013F77 File Offset: 0x00012177
		public unsafe virtual Shader standardWorldSpaceShader
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_get_standardWorldSpaceShader_Internal_Virtual_New_get_Shader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr3) : null;
			}
			set
			{
			}
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00012C20 File Offset: 0x00010E20
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 623973, RefRangeEnd = 623974, XrefRangeStart = 623969, XrefRangeEnd = 623973, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_standardShaderChanged(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_add_standardShaderChanged_Internal_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00012C7C File Offset: 0x00010E7C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 623978, RefRangeEnd = 623979, XrefRangeStart = 623974, XrefRangeEnd = 623978, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_standardShaderChanged(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_remove_standardShaderChanged_Internal_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00012CD8 File Offset: 0x00010ED8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 623983, RefRangeEnd = 623984, XrefRangeStart = 623979, XrefRangeEnd = 623983, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_standardWorldSpaceShaderChanged(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_add_standardWorldSpaceShaderChanged_Internal_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00012D34 File Offset: 0x00010F34
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 623988, RefRangeEnd = 623989, XrefRangeStart = 623984, XrefRangeEnd = 623988, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_standardWorldSpaceShaderChanged(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_remove_standardWorldSpaceShaderChanged_Internal_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00012D90 File Offset: 0x00010F90
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 623993, RefRangeEnd = 623994, XrefRangeStart = 623989, XrefRangeEnd = 623993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_atlasChanged(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_add_atlasChanged_Internal_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00012DEC File Offset: 0x00010FEC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 623998, RefRangeEnd = 623999, XrefRangeStart = 623994, XrefRangeEnd = 623998, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_atlasChanged(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_remove_atlasChanged_Internal_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00012E48 File Offset: 0x00011048
		[CallerCount(0)]
		public unsafe void InvokeAtlasChanged()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_InvokeAtlasChanged_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x060003B3 RID: 947 RVA: 0x00012E8C File Offset: 0x0001108C
		// (set) Token: 0x060003B4 RID: 948 RVA: 0x00012EF0 File Offset: 0x000110F0
		public unsafe virtual AtlasBase atlas
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_get_atlas_Public_Abstract_Virtual_New_get_AtlasBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<AtlasBase>(intPtr3) : null;
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_set_atlas_Public_Abstract_Virtual_New_set_Void_AtlasBase_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00012F54 File Offset: 0x00011154
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 623999, RefRangeEnd = 624000, XrefRangeStart = 623999, XrefRangeEnd = 623999, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InvokeUpdateMaterial(Material mat)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(mat);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_InvokeUpdateMaterial_Internal_Void_Material_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00012FB0 File Offset: 0x000111B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 624004, RefRangeEnd = 624005, XrefRangeStart = 624000, XrefRangeEnd = 624004, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_hierarchyChanged(HierarchyEvent value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_add_hierarchyChanged_Internal_add_Void_HierarchyEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x0001300C File Offset: 0x0001120C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 624009, RefRangeEnd = 624010, XrefRangeStart = 624005, XrefRangeEnd = 624009, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_hierarchyChanged(HierarchyEvent value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_remove_hierarchyChanged_Internal_rem_Void_HierarchyEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00013068 File Offset: 0x00011268
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 624010, RefRangeEnd = 624016, XrefRangeStart = 624010, XrefRangeEnd = 624010, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void InvokeHierarchyChanged(VisualElement ve, HierarchyChangeType changeType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ve);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref changeType;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_InvokeHierarchyChanged_Internal_Void_VisualElement_HierarchyChangeType_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x000130D4 File Offset: 0x000112D4
		[CallerCount(0)]
		public unsafe void InvokeBeforeUpdate()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_InvokeBeforeUpdate_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00013118 File Offset: 0x00011318
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 624036, RefRangeEnd = 624037, XrefRangeStart = 624016, XrefRangeEnd = 624036, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void UpdateElementUnderPointers()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseVisualElementPanel.NativeMethodInfoPtr_UpdateElementUnderPointers_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003BB RID: 955 RVA: 0x0001315C File Offset: 0x0001135C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 624041, RefRangeEnd = 624042, XrefRangeStart = 624037, XrefRangeEnd = 624041, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseVisualElementPanel.NativeMethodInfoPtr_Update_Public_Virtual_New_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003BC RID: 956 RVA: 0x000131AC File Offset: 0x000113AC
		// Note: this type is marked as 'beforefieldinit'.
		static BaseVisualElementPanel()
		{
			Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "BaseVisualElementPanel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr);
			BaseVisualElementPanel.NativeFieldInfoPtr_panelDisposed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, "panelDisposed");
			BaseVisualElementPanel.NativeFieldInfoPtr_m_Scale = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, "m_Scale");
			BaseVisualElementPanel.NativeFieldInfoPtr_yogaConfig = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, "yogaConfig");
			BaseVisualElementPanel.NativeFieldInfoPtr_m_PixelsPerPoint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, "m_PixelsPerPoint");
			BaseVisualElementPanel.NativeFieldInfoPtr_field_Private_PanelClearSettings_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, "<clearSettings>k__BackingField");
			BaseVisualElementPanel.NativeFieldInfoPtr_field_Private_Boolean_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, "<duringLayoutPhase>k__BackingField");
			BaseVisualElementPanel.NativeFieldInfoPtr_field_Private_RepaintData_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, "<repaintData>k__BackingField");
			BaseVisualElementPanel.NativeFieldInfoPtr_field_Private_ICursorManager_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, "<cursorManager>k__BackingField");
			BaseVisualElementPanel.NativeFieldInfoPtr_field_Private_ContextualMenuManager_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, "<contextualMenuManager>k__BackingField");
			BaseVisualElementPanel.NativeFieldInfoPtr_field_Private_Boolean_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, "<disposed>k__BackingField");
			BaseVisualElementPanel.NativeFieldInfoPtr_m_TopElementUnderPointers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, "m_TopElementUnderPointers");
			BaseVisualElementPanel.NativeFieldInfoPtr_standardShaderChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, "standardShaderChanged");
			BaseVisualElementPanel.NativeFieldInfoPtr_standardWorldSpaceShaderChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, "standardWorldSpaceShaderChanged");
			BaseVisualElementPanel.NativeFieldInfoPtr_atlasChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, "atlasChanged");
			BaseVisualElementPanel.NativeFieldInfoPtr_updateMaterial = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, "updateMaterial");
			BaseVisualElementPanel.NativeFieldInfoPtr_hierarchyChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, "hierarchyChanged");
			BaseVisualElementPanel.NativeFieldInfoPtr_beforeUpdate = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, "beforeUpdate");
			BaseVisualElementPanel.NativeMethodInfoPtr_get_IMGUIEventInterests_Public_Abstract_Virtual_New_get_EventInterests_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663672);
			BaseVisualElementPanel.NativeMethodInfoPtr_set_IMGUIEventInterests_Public_Abstract_Virtual_New_set_Void_EventInterests_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663673);
			BaseVisualElementPanel.NativeMethodInfoPtr_get_ownerObject_Public_Abstract_Virtual_New_get_ScriptableObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663674);
			BaseVisualElementPanel.NativeMethodInfoPtr_set_ownerObject_Protected_Abstract_Virtual_New_set_Void_ScriptableObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663675);
			BaseVisualElementPanel.NativeMethodInfoPtr_get_saveViewData_Public_Abstract_Virtual_New_get_SavePersistentViewData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663676);
			BaseVisualElementPanel.NativeMethodInfoPtr_get_getViewDataDictionary_Public_Abstract_Virtual_New_get_GetViewDataDictionary_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663677);
			BaseVisualElementPanel.NativeMethodInfoPtr_get_IMGUIContainersCount_Public_Abstract_Virtual_New_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663678);
			BaseVisualElementPanel.NativeMethodInfoPtr_set_IMGUIContainersCount_Public_Abstract_Virtual_New_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663679);
			BaseVisualElementPanel.NativeMethodInfoPtr_get_focusController_Public_Abstract_Virtual_New_get_FocusController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663680);
			BaseVisualElementPanel.NativeMethodInfoPtr_set_focusController_Public_Abstract_Virtual_New_set_Void_FocusController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663681);
			BaseVisualElementPanel.NativeMethodInfoPtr_get_rootIMGUIContainer_Public_Abstract_Virtual_New_get_IMGUIContainer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663682);
			BaseVisualElementPanel.NativeMethodInfoPtr_add_panelDisposed_Internal_add_Void_Action_1_BaseVisualElementPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663683);
			BaseVisualElementPanel.NativeMethodInfoPtr_remove_panelDisposed_Internal_rem_Void_Action_1_BaseVisualElementPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663684);
			BaseVisualElementPanel.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663685);
			BaseVisualElementPanel.NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663686);
			BaseVisualElementPanel.NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663687);
			BaseVisualElementPanel.NativeMethodInfoPtr_Repaint_Public_Abstract_Virtual_New_Void_Event_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663688);
			BaseVisualElementPanel.NativeMethodInfoPtr_ValidateLayout_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663689);
			BaseVisualElementPanel.NativeMethodInfoPtr_UpdateAnimations_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663690);
			BaseVisualElementPanel.NativeMethodInfoPtr_UpdateBindings_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663691);
			BaseVisualElementPanel.NativeMethodInfoPtr_ApplyStyles_Public_Abstract_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663692);
			BaseVisualElementPanel.NativeMethodInfoPtr_get_scale_Internal_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663693);
			BaseVisualElementPanel.NativeMethodInfoPtr_set_scale_Internal_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663694);
			BaseVisualElementPanel.NativeMethodInfoPtr_set_pixelsPerPoint_Internal_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663695);
			BaseVisualElementPanel.NativeMethodInfoPtr_get_scaledPixelsPerPoint_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663696);
			BaseVisualElementPanel.NativeMethodInfoPtr_get_clearSettings_Internal_get_PanelClearSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663697);
			BaseVisualElementPanel.NativeMethodInfoPtr_set_clearSettings_Internal_set_Void_PanelClearSettings_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663698);
			BaseVisualElementPanel.NativeMethodInfoPtr_get_duringLayoutPhase_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663699);
			BaseVisualElementPanel.NativeMethodInfoPtr_set_duringLayoutPhase_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663700);
			BaseVisualElementPanel.NativeMethodInfoPtr_get_version_Internal_Abstract_Virtual_New_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663701);
			BaseVisualElementPanel.NativeMethodInfoPtr_get_hierarchyVersion_Internal_Abstract_Virtual_New_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663702);
			BaseVisualElementPanel.NativeMethodInfoPtr_OnVersionChanged_Internal_Abstract_Virtual_New_Void_VisualElement_VersionChangeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663703);
			BaseVisualElementPanel.NativeMethodInfoPtr_get_repaintData_Internal_Virtual_New_get_RepaintData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663704);
			BaseVisualElementPanel.NativeMethodInfoPtr_set_repaintData_Internal_Virtual_New_set_Void_RepaintData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663705);
			BaseVisualElementPanel.NativeMethodInfoPtr_get_cursorManager_Internal_Virtual_New_get_ICursorManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663706);
			BaseVisualElementPanel.NativeMethodInfoPtr_set_cursorManager_Internal_Virtual_New_set_Void_ICursorManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663707);
			BaseVisualElementPanel.NativeMethodInfoPtr_get_contextualMenuManager_Public_Virtual_Final_New_get_ContextualMenuManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663708);
			BaseVisualElementPanel.NativeMethodInfoPtr_set_contextualMenuManager_Internal_set_Void_ContextualMenuManager_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663709);
			BaseVisualElementPanel.NativeMethodInfoPtr_get_visualTree_Public_Abstract_Virtual_New_get_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663710);
			BaseVisualElementPanel.NativeMethodInfoPtr_get_dispatcher_Public_Abstract_Virtual_New_get_EventDispatcher_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663711);
			BaseVisualElementPanel.NativeMethodInfoPtr_set_dispatcher_Public_Abstract_Virtual_New_set_Void_EventDispatcher_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663712);
			BaseVisualElementPanel.NativeMethodInfoPtr_SendEvent_Internal_Void_EventBase_DispatchMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663713);
			BaseVisualElementPanel.NativeMethodInfoPtr_get_scheduler_Internal_Abstract_Virtual_New_get_IScheduler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663714);
			BaseVisualElementPanel.NativeMethodInfoPtr_get_styleAnimationSystem_Internal_Abstract_Virtual_New_get_IStylePropertyAnimationSystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663715);
			BaseVisualElementPanel.NativeMethodInfoPtr_set_styleAnimationSystem_Internal_Abstract_Virtual_New_set_Void_IStylePropertyAnimationSystem_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663716);
			BaseVisualElementPanel.NativeMethodInfoPtr_get_contextType_Public_Abstract_Virtual_New_get_ContextType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663717);
			BaseVisualElementPanel.NativeMethodInfoPtr_set_contextType_Protected_Abstract_Virtual_New_set_Void_ContextType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663718);
			BaseVisualElementPanel.NativeMethodInfoPtr_Pick_Public_Abstract_Virtual_New_VisualElement_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663719);
			BaseVisualElementPanel.NativeMethodInfoPtr_PickAll_Public_Abstract_Virtual_New_VisualElement_Vector2_List_1_VisualElement_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663720);
			BaseVisualElementPanel.NativeMethodInfoPtr_get_disposed_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663721);
			BaseVisualElementPanel.NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663722);
			BaseVisualElementPanel.NativeMethodInfoPtr_GetUpdater_Internal_Abstract_Virtual_New_IVisualTreeUpdater_VisualTreeUpdatePhase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663723);
			BaseVisualElementPanel.NativeMethodInfoPtr_GetTopElementUnderPointer_Internal_VisualElement_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663724);
			BaseVisualElementPanel.NativeMethodInfoPtr_RecomputeTopElementUnderPointer_Internal_VisualElement_Int32_Vector2_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663725);
			BaseVisualElementPanel.NativeMethodInfoPtr_ClearCachedElementUnderPointer_Internal_Void_Int32_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663726);
			BaseVisualElementPanel.NativeMethodInfoPtr_CommitElementUnderPointers_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663727);
			BaseVisualElementPanel.NativeMethodInfoPtr_get_standardShader_Internal_Abstract_Virtual_New_get_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663728);
			BaseVisualElementPanel.NativeMethodInfoPtr_get_standardWorldSpaceShader_Internal_Virtual_New_get_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663729);
			BaseVisualElementPanel.NativeMethodInfoPtr_add_standardShaderChanged_Internal_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663730);
			BaseVisualElementPanel.NativeMethodInfoPtr_remove_standardShaderChanged_Internal_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663731);
			BaseVisualElementPanel.NativeMethodInfoPtr_add_standardWorldSpaceShaderChanged_Internal_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663732);
			BaseVisualElementPanel.NativeMethodInfoPtr_remove_standardWorldSpaceShaderChanged_Internal_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663733);
			BaseVisualElementPanel.NativeMethodInfoPtr_add_atlasChanged_Internal_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663734);
			BaseVisualElementPanel.NativeMethodInfoPtr_remove_atlasChanged_Internal_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663735);
			BaseVisualElementPanel.NativeMethodInfoPtr_InvokeAtlasChanged_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663736);
			BaseVisualElementPanel.NativeMethodInfoPtr_get_atlas_Public_Abstract_Virtual_New_get_AtlasBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663737);
			BaseVisualElementPanel.NativeMethodInfoPtr_set_atlas_Public_Abstract_Virtual_New_set_Void_AtlasBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663738);
			BaseVisualElementPanel.NativeMethodInfoPtr_InvokeUpdateMaterial_Internal_Void_Material_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663739);
			BaseVisualElementPanel.NativeMethodInfoPtr_add_hierarchyChanged_Internal_add_Void_HierarchyEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663740);
			BaseVisualElementPanel.NativeMethodInfoPtr_remove_hierarchyChanged_Internal_rem_Void_HierarchyEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663741);
			BaseVisualElementPanel.NativeMethodInfoPtr_InvokeHierarchyChanged_Internal_Void_VisualElement_HierarchyChangeType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663742);
			BaseVisualElementPanel.NativeMethodInfoPtr_InvokeBeforeUpdate_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663743);
			BaseVisualElementPanel.NativeMethodInfoPtr_UpdateElementUnderPointers_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663744);
			BaseVisualElementPanel.NativeMethodInfoPtr_Update_Public_Virtual_New_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseVisualElementPanel>.NativeClassPtr, 100663745);
		}

		// Token: 0x060003BD RID: 957 RVA: 0x000022B4 File Offset: 0x000004B4
		public BaseVisualElementPanel(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x060003BE RID: 958 RVA: 0x000138F8 File Offset: 0x00011AF8
		// (set) Token: 0x060003BF RID: 959 RVA: 0x0001392C File Offset: 0x00011B2C
		public unsafe Action<BaseVisualElementPanel> panelDisposed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_panelDisposed);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<BaseVisualElementPanel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_panelDisposed), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x060003C0 RID: 960 RVA: 0x00013954 File Offset: 0x00011B54
		// (set) Token: 0x060003C1 RID: 961 RVA: 0x0001397C File Offset: 0x00011B7C
		public unsafe float m_Scale
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_m_Scale);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_m_Scale)) = value;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x000139A0 File Offset: 0x00011BA0
		// (set) Token: 0x060003C3 RID: 963 RVA: 0x000139D4 File Offset: 0x00011BD4
		public unsafe YogaConfig yogaConfig
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_yogaConfig);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<YogaConfig>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_yogaConfig), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x000139FC File Offset: 0x00011BFC
		// (set) Token: 0x060003C5 RID: 965 RVA: 0x00013A24 File Offset: 0x00011C24
		public unsafe float m_PixelsPerPoint
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_m_PixelsPerPoint);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_m_PixelsPerPoint)) = value;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x00013A48 File Offset: 0x00011C48
		// (set) Token: 0x060003C7 RID: 967 RVA: 0x00013A70 File Offset: 0x00011C70
		public unsafe PanelClearSettings field_Private_PanelClearSettings_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_field_Private_PanelClearSettings_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_field_Private_PanelClearSettings_0)) = value;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x00013A94 File Offset: 0x00011C94
		// (set) Token: 0x060003C9 RID: 969 RVA: 0x00013ABC File Offset: 0x00011CBC
		public unsafe bool field_Private_Boolean_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_field_Private_Boolean_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_field_Private_Boolean_0)) = value;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060003CA RID: 970 RVA: 0x00013AE0 File Offset: 0x00011CE0
		// (set) Token: 0x060003CB RID: 971 RVA: 0x00013B14 File Offset: 0x00011D14
		public unsafe RepaintData field_Private_RepaintData_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_field_Private_RepaintData_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RepaintData>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_field_Private_RepaintData_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x060003CC RID: 972 RVA: 0x00013B3C File Offset: 0x00011D3C
		// (set) Token: 0x060003CD RID: 973 RVA: 0x00013B70 File Offset: 0x00011D70
		public unsafe ICursorManager field_Private_ICursorManager_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_field_Private_ICursorManager_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICursorManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_field_Private_ICursorManager_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x060003CE RID: 974 RVA: 0x00013B98 File Offset: 0x00011D98
		// (set) Token: 0x060003CF RID: 975 RVA: 0x00013BCC File Offset: 0x00011DCC
		public unsafe ContextualMenuManager field_Private_ContextualMenuManager_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_field_Private_ContextualMenuManager_0);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ContextualMenuManager>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_field_Private_ContextualMenuManager_0), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x00013BF4 File Offset: 0x00011DF4
		// (set) Token: 0x060003D1 RID: 977 RVA: 0x00013C1C File Offset: 0x00011E1C
		public unsafe bool field_Private_Boolean_1
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_field_Private_Boolean_1);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_field_Private_Boolean_1)) = value;
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x060003D2 RID: 978 RVA: 0x00013C40 File Offset: 0x00011E40
		// (set) Token: 0x060003D3 RID: 979 RVA: 0x00013C74 File Offset: 0x00011E74
		public unsafe ElementUnderPointer m_TopElementUnderPointers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_m_TopElementUnderPointers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ElementUnderPointer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_m_TopElementUnderPointers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x060003D4 RID: 980 RVA: 0x00013C9C File Offset: 0x00011E9C
		// (set) Token: 0x060003D5 RID: 981 RVA: 0x00013CD0 File Offset: 0x00011ED0
		public unsafe Action standardShaderChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_standardShaderChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_standardShaderChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x060003D6 RID: 982 RVA: 0x00013CF8 File Offset: 0x00011EF8
		// (set) Token: 0x060003D7 RID: 983 RVA: 0x00013D2C File Offset: 0x00011F2C
		public unsafe Action standardWorldSpaceShaderChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_standardWorldSpaceShaderChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_standardWorldSpaceShaderChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x00013D54 File Offset: 0x00011F54
		// (set) Token: 0x060003D9 RID: 985 RVA: 0x00013D88 File Offset: 0x00011F88
		public unsafe Action atlasChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_atlasChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_atlasChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x060003DA RID: 986 RVA: 0x00013DB0 File Offset: 0x00011FB0
		// (set) Token: 0x060003DB RID: 987 RVA: 0x00013DE4 File Offset: 0x00011FE4
		public unsafe Action<Material> updateMaterial
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_updateMaterial);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<Material>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_updateMaterial), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x060003DC RID: 988 RVA: 0x00013E0C File Offset: 0x0001200C
		// (set) Token: 0x060003DD RID: 989 RVA: 0x00013E40 File Offset: 0x00012040
		public unsafe HierarchyEvent hierarchyChanged
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_hierarchyChanged);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HierarchyEvent>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_hierarchyChanged), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060003DE RID: 990 RVA: 0x00013E68 File Offset: 0x00012068
		// (set) Token: 0x060003DF RID: 991 RVA: 0x00013E9C File Offset: 0x0001209C
		public unsafe Action<IPanel> beforeUpdate
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_beforeUpdate);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<IPanel>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseVisualElementPanel.NativeFieldInfoPtr_beforeUpdate), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x060003E1 RID: 993 RVA: 0x00013EDC File Offset: 0x000120DC
		// (set) Token: 0x060003E2 RID: 994 RVA: 0x00013F1C File Offset: 0x0001211C
		public PanelClearFlags clearFlags
		{
			get
			{
				PanelClearFlags panelClearFlags = PanelClearFlags.None;
				bool clearColor = this.clearSettings.clearColor;
				if (clearColor)
				{
					panelClearFlags |= PanelClearFlags.Color;
				}
				bool clearDepthStencil = this.clearSettings.clearDepthStencil;
				if (clearDepthStencil)
				{
					panelClearFlags |= PanelClearFlags.Depth;
				}
				return panelClearFlags;
			}
			set
			{
				PanelClearSettings clearSettings = this.clearSettings;
				clearSettings.clearColor = (value & PanelClearFlags.Color) == PanelClearFlags.Color;
				clearSettings.clearDepthStencil = (value & PanelClearFlags.Depth) == PanelClearFlags.Depth;
				this.clearSettings = clearSettings;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x060003E3 RID: 995 RVA: 0x00013F54 File Offset: 0x00012154
		public bool isDirty
		{
			get
			{
				return this.version != this.repaintVersion;
			}
		}

		// Token: 0x060003E5 RID: 997 RVA: 0x00003789 File Offset: 0x00001989
		public void InvokeStandardShaderChanged()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x00003789 File Offset: 0x00001989
		public void InvokeStandardWorldSpaceShaderChanged()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x00003789 File Offset: 0x00001989
		public void add_updateMaterial(Action<Material> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x00003789 File Offset: 0x00001989
		public void remove_updateMaterial(Action<Material> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060003E9 RID: 1001 RVA: 0x00003789 File Offset: 0x00001989
		public void add_beforeUpdate(Action<IPanel> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060003EA RID: 1002 RVA: 0x00003789 File Offset: 0x00001989
		public void remove_beforeUpdate(Action<IPanel> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0400027D RID: 637
		private static readonly IntPtr NativeFieldInfoPtr_panelDisposed;

		// Token: 0x0400027E RID: 638
		private static readonly IntPtr NativeFieldInfoPtr_m_Scale;

		// Token: 0x0400027F RID: 639
		private static readonly IntPtr NativeFieldInfoPtr_yogaConfig;

		// Token: 0x04000280 RID: 640
		private static readonly IntPtr NativeFieldInfoPtr_m_PixelsPerPoint;

		// Token: 0x04000281 RID: 641
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_PanelClearSettings_0;

		// Token: 0x04000282 RID: 642
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_0;

		// Token: 0x04000283 RID: 643
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_RepaintData_0;

		// Token: 0x04000284 RID: 644
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ICursorManager_0;

		// Token: 0x04000285 RID: 645
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_ContextualMenuManager_0;

		// Token: 0x04000286 RID: 646
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Boolean_1;

		// Token: 0x04000287 RID: 647
		private static readonly IntPtr NativeFieldInfoPtr_m_TopElementUnderPointers;

		// Token: 0x04000288 RID: 648
		private static readonly IntPtr NativeFieldInfoPtr_standardShaderChanged;

		// Token: 0x04000289 RID: 649
		private static readonly IntPtr NativeFieldInfoPtr_standardWorldSpaceShaderChanged;

		// Token: 0x0400028A RID: 650
		private static readonly IntPtr NativeFieldInfoPtr_atlasChanged;

		// Token: 0x0400028B RID: 651
		private static readonly IntPtr NativeFieldInfoPtr_updateMaterial;

		// Token: 0x0400028C RID: 652
		private static readonly IntPtr NativeFieldInfoPtr_hierarchyChanged;

		// Token: 0x0400028D RID: 653
		private static readonly IntPtr NativeFieldInfoPtr_beforeUpdate;

		// Token: 0x0400028E RID: 654
		private static readonly IntPtr NativeMethodInfoPtr_get_IMGUIEventInterests_Public_Abstract_Virtual_New_get_EventInterests_0;

		// Token: 0x0400028F RID: 655
		private static readonly IntPtr NativeMethodInfoPtr_set_IMGUIEventInterests_Public_Abstract_Virtual_New_set_Void_EventInterests_0;

		// Token: 0x04000290 RID: 656
		private static readonly IntPtr NativeMethodInfoPtr_get_ownerObject_Public_Abstract_Virtual_New_get_ScriptableObject_0;

		// Token: 0x04000291 RID: 657
		private static readonly IntPtr NativeMethodInfoPtr_set_ownerObject_Protected_Abstract_Virtual_New_set_Void_ScriptableObject_0;

		// Token: 0x04000292 RID: 658
		private static readonly IntPtr NativeMethodInfoPtr_get_saveViewData_Public_Abstract_Virtual_New_get_SavePersistentViewData_0;

		// Token: 0x04000293 RID: 659
		private static readonly IntPtr NativeMethodInfoPtr_get_getViewDataDictionary_Public_Abstract_Virtual_New_get_GetViewDataDictionary_0;

		// Token: 0x04000294 RID: 660
		private static readonly IntPtr NativeMethodInfoPtr_get_IMGUIContainersCount_Public_Abstract_Virtual_New_get_Int32_0;

		// Token: 0x04000295 RID: 661
		private static readonly IntPtr NativeMethodInfoPtr_set_IMGUIContainersCount_Public_Abstract_Virtual_New_set_Void_Int32_0;

		// Token: 0x04000296 RID: 662
		private static readonly IntPtr NativeMethodInfoPtr_get_focusController_Public_Abstract_Virtual_New_get_FocusController_0;

		// Token: 0x04000297 RID: 663
		private static readonly IntPtr NativeMethodInfoPtr_set_focusController_Public_Abstract_Virtual_New_set_Void_FocusController_0;

		// Token: 0x04000298 RID: 664
		private static readonly IntPtr NativeMethodInfoPtr_get_rootIMGUIContainer_Public_Abstract_Virtual_New_get_IMGUIContainer_0;

		// Token: 0x04000299 RID: 665
		private static readonly IntPtr NativeMethodInfoPtr_add_panelDisposed_Internal_add_Void_Action_1_BaseVisualElementPanel_0;

		// Token: 0x0400029A RID: 666
		private static readonly IntPtr NativeMethodInfoPtr_remove_panelDisposed_Internal_rem_Void_Action_1_BaseVisualElementPanel_0;

		// Token: 0x0400029B RID: 667
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x0400029C RID: 668
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Virtual_Final_New_Void_0;

		// Token: 0x0400029D RID: 669
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_New_Void_Boolean_0;

		// Token: 0x0400029E RID: 670
		private static readonly IntPtr NativeMethodInfoPtr_Repaint_Public_Abstract_Virtual_New_Void_Event_0;

		// Token: 0x0400029F RID: 671
		private static readonly IntPtr NativeMethodInfoPtr_ValidateLayout_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x040002A0 RID: 672
		private static readonly IntPtr NativeMethodInfoPtr_UpdateAnimations_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x040002A1 RID: 673
		private static readonly IntPtr NativeMethodInfoPtr_UpdateBindings_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x040002A2 RID: 674
		private static readonly IntPtr NativeMethodInfoPtr_ApplyStyles_Public_Abstract_Virtual_New_Void_0;

		// Token: 0x040002A3 RID: 675
		private static readonly IntPtr NativeMethodInfoPtr_get_scale_Internal_get_Single_0;

		// Token: 0x040002A4 RID: 676
		private static readonly IntPtr NativeMethodInfoPtr_set_scale_Internal_set_Void_Single_0;

		// Token: 0x040002A5 RID: 677
		private static readonly IntPtr NativeMethodInfoPtr_set_pixelsPerPoint_Internal_set_Void_Single_0;

		// Token: 0x040002A6 RID: 678
		private static readonly IntPtr NativeMethodInfoPtr_get_scaledPixelsPerPoint_Public_get_Single_0;

		// Token: 0x040002A7 RID: 679
		private static readonly IntPtr NativeMethodInfoPtr_get_clearSettings_Internal_get_PanelClearSettings_0;

		// Token: 0x040002A8 RID: 680
		private static readonly IntPtr NativeMethodInfoPtr_set_clearSettings_Internal_set_Void_PanelClearSettings_0;

		// Token: 0x040002A9 RID: 681
		private static readonly IntPtr NativeMethodInfoPtr_get_duringLayoutPhase_Internal_get_Boolean_0;

		// Token: 0x040002AA RID: 682
		private static readonly IntPtr NativeMethodInfoPtr_set_duringLayoutPhase_Internal_set_Void_Boolean_0;

		// Token: 0x040002AB RID: 683
		private static readonly IntPtr NativeMethodInfoPtr_get_version_Internal_Abstract_Virtual_New_get_UInt32_0;

		// Token: 0x040002AC RID: 684
		private static readonly IntPtr NativeMethodInfoPtr_get_hierarchyVersion_Internal_Abstract_Virtual_New_get_UInt32_0;

		// Token: 0x040002AD RID: 685
		private static readonly IntPtr NativeMethodInfoPtr_OnVersionChanged_Internal_Abstract_Virtual_New_Void_VisualElement_VersionChangeType_0;

		// Token: 0x040002AE RID: 686
		private static readonly IntPtr NativeMethodInfoPtr_get_repaintData_Internal_Virtual_New_get_RepaintData_0;

		// Token: 0x040002AF RID: 687
		private static readonly IntPtr NativeMethodInfoPtr_set_repaintData_Internal_Virtual_New_set_Void_RepaintData_0;

		// Token: 0x040002B0 RID: 688
		private static readonly IntPtr NativeMethodInfoPtr_get_cursorManager_Internal_Virtual_New_get_ICursorManager_0;

		// Token: 0x040002B1 RID: 689
		private static readonly IntPtr NativeMethodInfoPtr_set_cursorManager_Internal_Virtual_New_set_Void_ICursorManager_0;

		// Token: 0x040002B2 RID: 690
		private static readonly IntPtr NativeMethodInfoPtr_get_contextualMenuManager_Public_Virtual_Final_New_get_ContextualMenuManager_0;

		// Token: 0x040002B3 RID: 691
		private static readonly IntPtr NativeMethodInfoPtr_set_contextualMenuManager_Internal_set_Void_ContextualMenuManager_0;

		// Token: 0x040002B4 RID: 692
		private static readonly IntPtr NativeMethodInfoPtr_get_visualTree_Public_Abstract_Virtual_New_get_VisualElement_0;

		// Token: 0x040002B5 RID: 693
		private static readonly IntPtr NativeMethodInfoPtr_get_dispatcher_Public_Abstract_Virtual_New_get_EventDispatcher_0;

		// Token: 0x040002B6 RID: 694
		private static readonly IntPtr NativeMethodInfoPtr_set_dispatcher_Public_Abstract_Virtual_New_set_Void_EventDispatcher_0;

		// Token: 0x040002B7 RID: 695
		private static readonly IntPtr NativeMethodInfoPtr_SendEvent_Internal_Void_EventBase_DispatchMode_0;

		// Token: 0x040002B8 RID: 696
		private static readonly IntPtr NativeMethodInfoPtr_get_scheduler_Internal_Abstract_Virtual_New_get_IScheduler_0;

		// Token: 0x040002B9 RID: 697
		private static readonly IntPtr NativeMethodInfoPtr_get_styleAnimationSystem_Internal_Abstract_Virtual_New_get_IStylePropertyAnimationSystem_0;

		// Token: 0x040002BA RID: 698
		private static readonly IntPtr NativeMethodInfoPtr_set_styleAnimationSystem_Internal_Abstract_Virtual_New_set_Void_IStylePropertyAnimationSystem_0;

		// Token: 0x040002BB RID: 699
		private static readonly IntPtr NativeMethodInfoPtr_get_contextType_Public_Abstract_Virtual_New_get_ContextType_0;

		// Token: 0x040002BC RID: 700
		private static readonly IntPtr NativeMethodInfoPtr_set_contextType_Protected_Abstract_Virtual_New_set_Void_ContextType_0;

		// Token: 0x040002BD RID: 701
		private static readonly IntPtr NativeMethodInfoPtr_Pick_Public_Abstract_Virtual_New_VisualElement_Vector2_0;

		// Token: 0x040002BE RID: 702
		private static readonly IntPtr NativeMethodInfoPtr_PickAll_Public_Abstract_Virtual_New_VisualElement_Vector2_List_1_VisualElement_0;

		// Token: 0x040002BF RID: 703
		private static readonly IntPtr NativeMethodInfoPtr_get_disposed_Internal_get_Boolean_0;

		// Token: 0x040002C0 RID: 704
		private static readonly IntPtr NativeMethodInfoPtr_set_disposed_Private_set_Void_Boolean_0;

		// Token: 0x040002C1 RID: 705
		private static readonly IntPtr NativeMethodInfoPtr_GetUpdater_Internal_Abstract_Virtual_New_IVisualTreeUpdater_VisualTreeUpdatePhase_0;

		// Token: 0x040002C2 RID: 706
		private static readonly IntPtr NativeMethodInfoPtr_GetTopElementUnderPointer_Internal_VisualElement_Int32_0;

		// Token: 0x040002C3 RID: 707
		private static readonly IntPtr NativeMethodInfoPtr_RecomputeTopElementUnderPointer_Internal_VisualElement_Int32_Vector2_EventBase_0;

		// Token: 0x040002C4 RID: 708
		private static readonly IntPtr NativeMethodInfoPtr_ClearCachedElementUnderPointer_Internal_Void_Int32_EventBase_0;

		// Token: 0x040002C5 RID: 709
		private static readonly IntPtr NativeMethodInfoPtr_CommitElementUnderPointers_Internal_Void_0;

		// Token: 0x040002C6 RID: 710
		private static readonly IntPtr NativeMethodInfoPtr_get_standardShader_Internal_Abstract_Virtual_New_get_Shader_0;

		// Token: 0x040002C7 RID: 711
		private static readonly IntPtr NativeMethodInfoPtr_get_standardWorldSpaceShader_Internal_Virtual_New_get_Shader_0;

		// Token: 0x040002C8 RID: 712
		private static readonly IntPtr NativeMethodInfoPtr_add_standardShaderChanged_Internal_add_Void_Action_0;

		// Token: 0x040002C9 RID: 713
		private static readonly IntPtr NativeMethodInfoPtr_remove_standardShaderChanged_Internal_rem_Void_Action_0;

		// Token: 0x040002CA RID: 714
		private static readonly IntPtr NativeMethodInfoPtr_add_standardWorldSpaceShaderChanged_Internal_add_Void_Action_0;

		// Token: 0x040002CB RID: 715
		private static readonly IntPtr NativeMethodInfoPtr_remove_standardWorldSpaceShaderChanged_Internal_rem_Void_Action_0;

		// Token: 0x040002CC RID: 716
		private static readonly IntPtr NativeMethodInfoPtr_add_atlasChanged_Internal_add_Void_Action_0;

		// Token: 0x040002CD RID: 717
		private static readonly IntPtr NativeMethodInfoPtr_remove_atlasChanged_Internal_rem_Void_Action_0;

		// Token: 0x040002CE RID: 718
		private static readonly IntPtr NativeMethodInfoPtr_InvokeAtlasChanged_Protected_Void_0;

		// Token: 0x040002CF RID: 719
		private static readonly IntPtr NativeMethodInfoPtr_get_atlas_Public_Abstract_Virtual_New_get_AtlasBase_0;

		// Token: 0x040002D0 RID: 720
		private static readonly IntPtr NativeMethodInfoPtr_set_atlas_Public_Abstract_Virtual_New_set_Void_AtlasBase_0;

		// Token: 0x040002D1 RID: 721
		private static readonly IntPtr NativeMethodInfoPtr_InvokeUpdateMaterial_Internal_Void_Material_0;

		// Token: 0x040002D2 RID: 722
		private static readonly IntPtr NativeMethodInfoPtr_add_hierarchyChanged_Internal_add_Void_HierarchyEvent_0;

		// Token: 0x040002D3 RID: 723
		private static readonly IntPtr NativeMethodInfoPtr_remove_hierarchyChanged_Internal_rem_Void_HierarchyEvent_0;

		// Token: 0x040002D4 RID: 724
		private static readonly IntPtr NativeMethodInfoPtr_InvokeHierarchyChanged_Internal_Void_VisualElement_HierarchyChangeType_0;

		// Token: 0x040002D5 RID: 725
		private static readonly IntPtr NativeMethodInfoPtr_InvokeBeforeUpdate_Internal_Void_0;

		// Token: 0x040002D6 RID: 726
		private static readonly IntPtr NativeMethodInfoPtr_UpdateElementUnderPointers_Internal_Void_0;

		// Token: 0x040002D7 RID: 727
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Virtual_New_Void_0;
	}
}
