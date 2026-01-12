using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200005E RID: 94
	public class BaseRuntimePanel : Panel
	{
		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000482 RID: 1154 RVA: 0x0001677C File Offset: 0x0001497C
		// (set) Token: 0x06000483 RID: 1155 RVA: 0x000167D4 File Offset: 0x000149D4
		public unsafe virtual GameObject selectableGameObject
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRuntimePanel.NativeMethodInfoPtr_get_selectableGameObject_Public_Virtual_Final_New_get_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 624411, RefRangeEnd = 624413, XrefRangeStart = 624404, XrefRangeEnd = 624411, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRuntimePanel.NativeMethodInfoPtr_set_selectableGameObject_Public_Virtual_Final_New_set_Void_GameObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000484 RID: 1156 RVA: 0x00016830 File Offset: 0x00014A30
		// (set) Token: 0x06000485 RID: 1157 RVA: 0x00016880 File Offset: 0x00014A80
		public unsafe float sortingPriority
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRuntimePanel.NativeMethodInfoPtr_get_sortingPriority_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 624418, RefRangeEnd = 624422, XrefRangeStart = 624413, XrefRangeEnd = 624418, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRuntimePanel.NativeMethodInfoPtr_set_sortingPriority_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000486 RID: 1158 RVA: 0x000168D4 File Offset: 0x00014AD4
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 624426, RefRangeEnd = 624433, XrefRangeStart = 624422, XrefRangeEnd = 624426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void add_destroyed(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRuntimePanel.NativeMethodInfoPtr_add_destroyed_Public_add_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x00016930 File Offset: 0x00014B30
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 624437, RefRangeEnd = 624441, XrefRangeStart = 624433, XrefRangeEnd = 624437, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void remove_destroyed(Action value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRuntimePanel.NativeMethodInfoPtr_remove_destroyed_Public_rem_Void_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x0001698C File Offset: 0x00014B8C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 624454, RefRangeEnd = 624455, XrefRangeStart = 624441, XrefRangeEnd = 624454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe BaseRuntimePanel(ScriptableObject ownerObject, EventDispatcher dispatcher = null)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(ownerObject);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(dispatcher);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRuntimePanel.NativeMethodInfoPtr__ctor_Protected_Void_ScriptableObject_EventDispatcher_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000489 RID: 1161 RVA: 0x00016A08 File Offset: 0x00014C08
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624455, XrefRangeEnd = 624470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Dispose(bool disposing)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref disposing;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseRuntimePanel.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x00016A68 File Offset: 0x00014C68
		// (set) Token: 0x060004B3 RID: 1203 RVA: 0x000176BC File Offset: 0x000158BC
		public unsafe override Shader standardWorldSpaceShader
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseRuntimePanel.NativeMethodInfoPtr_get_standardWorldSpaceShader_Internal_Virtual_get_Shader_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr3) : null;
			}
			set
			{
				bool flag = this.m_StandardWorldSpaceShader != value;
				if (flag)
				{
					this.m_StandardWorldSpaceShader = value;
					base.InvokeStandardWorldSpaceShaderChanged();
				}
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x00016ACC File Offset: 0x00014CCC
		// (set) Token: 0x0600048C RID: 1164 RVA: 0x00016B1C File Offset: 0x00014D1C
		public unsafe bool drawToCameras
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 624470, RefRangeEnd = 624471, XrefRangeStart = 624470, XrefRangeEnd = 624470, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRuntimePanel.NativeMethodInfoPtr_get_drawToCameras_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 624474, RefRangeEnd = 624475, XrefRangeStart = 624471, XrefRangeEnd = 624474, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRuntimePanel.NativeMethodInfoPtr_set_drawToCameras_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x00016B70 File Offset: 0x00014D70
		// (set) Token: 0x0600048E RID: 1166 RVA: 0x00016BC0 File Offset: 0x00014DC0
		public unsafe int targetDisplay
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRuntimePanel.NativeMethodInfoPtr_get_targetDisplay_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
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
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRuntimePanel.NativeMethodInfoPtr_set_targetDisplay_Internal_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x0600048F RID: 1167 RVA: 0x00016C14 File Offset: 0x00014E14
		public unsafe int screenRenderingWidth
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624475, XrefRangeEnd = 624483, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRuntimePanel.NativeMethodInfoPtr_get_screenRenderingWidth_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x00016C64 File Offset: 0x00014E64
		public unsafe int screenRenderingHeight
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624483, XrefRangeEnd = 624491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRuntimePanel.NativeMethodInfoPtr_get_screenRenderingHeight_Internal_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x00016CB4 File Offset: 0x00014EB4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624491, XrefRangeEnd = 624504, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Repaint(Event e)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(e);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), BaseRuntimePanel.NativeMethodInfoPtr_Repaint_Public_Virtual_Void_Event_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x00016D18 File Offset: 0x00014F18
		// (set) Token: 0x06000493 RID: 1171 RVA: 0x00016D70 File Offset: 0x00014F70
		public unsafe Func<Vector2, Vector2> screenToPanelSpace
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRuntimePanel.NativeMethodInfoPtr_get_screenToPanelSpace_Public_get_Func_2_Vector2_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Func<Vector2, Vector2>>(intPtr3) : null;
			}
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 624510, RefRangeEnd = 624512, XrefRangeStart = 624504, XrefRangeEnd = 624510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRuntimePanel.NativeMethodInfoPtr_set_screenToPanelSpace_Public_set_Void_Func_2_Vector2_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x00016DCC File Offset: 0x00014FCC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 624512, RefRangeEnd = 624513, XrefRangeStart = 624512, XrefRangeEnd = 624512, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Vector2 ScreenToPanel(Vector2 screen)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref screen;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRuntimePanel.NativeMethodInfoPtr_ScreenToPanel_Internal_Vector2_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x00016E30 File Offset: 0x00015030
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 624517, RefRangeEnd = 624520, XrefRangeStart = 624513, XrefRangeEnd = 624517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ScreenToPanel(Vector2 screenPosition, Vector2 screenDelta, out Vector2 panelPosition, out Vector2 panelDelta, bool allowOutside = false)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref screenPosition;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref screenDelta;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &panelPosition;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &panelDelta;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowOutside;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRuntimePanel.NativeMethodInfoPtr_ScreenToPanel_Internal_Boolean_Vector2_Vector2_byref_Vector2_byref_Vector2_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x00016EE0 File Offset: 0x000150E0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 624561, RefRangeEnd = 624563, XrefRangeStart = 624520, XrefRangeEnd = 624561, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void AssignPanelToComponents(BaseRuntimePanel panel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(panel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRuntimePanel.NativeMethodInfoPtr_AssignPanelToComponents_Private_Void_BaseRuntimePanel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x00016F3C File Offset: 0x0001513C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 624569, RefRangeEnd = 624571, XrefRangeStart = 624563, XrefRangeEnd = 624569, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PointerLeavesPanel(int pointerId, Vector2 position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRuntimePanel.NativeMethodInfoPtr_PointerLeavesPanel_Internal_Void_Int32_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x00016FA4 File Offset: 0x000151A4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 624575, RefRangeEnd = 624577, XrefRangeStart = 624571, XrefRangeEnd = 624575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void PointerEntersPanel(int pointerId, Vector2 position)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerId;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref position;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRuntimePanel.NativeMethodInfoPtr_PointerEntersPanel_Internal_Void_Int32_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x0001700C File Offset: 0x0001520C
		// Note: this type is marked as 'beforefieldinit'.
		static BaseRuntimePanel()
		{
			Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "BaseRuntimePanel");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr);
			BaseRuntimePanel.NativeFieldInfoPtr_m_SelectableGameObject = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, "m_SelectableGameObject");
			BaseRuntimePanel.NativeFieldInfoPtr_s_CurrentRuntimePanelCounter = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, "s_CurrentRuntimePanelCounter");
			BaseRuntimePanel.NativeFieldInfoPtr_m_RuntimePanelCreationIndex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, "m_RuntimePanelCreationIndex");
			BaseRuntimePanel.NativeFieldInfoPtr_m_SortingPriority = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, "m_SortingPriority");
			BaseRuntimePanel.NativeFieldInfoPtr_destroyed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, "destroyed");
			BaseRuntimePanel.NativeFieldInfoPtr_m_StandardWorldSpaceShader = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, "m_StandardWorldSpaceShader");
			BaseRuntimePanel.NativeFieldInfoPtr_m_DrawToCameras = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, "m_DrawToCameras");
			BaseRuntimePanel.NativeFieldInfoPtr_targetTexture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, "targetTexture");
			BaseRuntimePanel.NativeFieldInfoPtr_panelToWorld = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, "panelToWorld");
			BaseRuntimePanel.NativeFieldInfoPtr_field_Private_Int32_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, "<targetDisplay>k__BackingField");
			BaseRuntimePanel.NativeFieldInfoPtr_DefaultScreenToPanelSpace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, "DefaultScreenToPanelSpace");
			BaseRuntimePanel.NativeFieldInfoPtr_m_ScreenToPanelSpace = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, "m_ScreenToPanelSpace");
			BaseRuntimePanel.NativeMethodInfoPtr_get_selectableGameObject_Public_Virtual_Final_New_get_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, 100663805);
			BaseRuntimePanel.NativeMethodInfoPtr_set_selectableGameObject_Public_Virtual_Final_New_set_Void_GameObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, 100663806);
			BaseRuntimePanel.NativeMethodInfoPtr_get_sortingPriority_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, 100663807);
			BaseRuntimePanel.NativeMethodInfoPtr_set_sortingPriority_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, 100663808);
			BaseRuntimePanel.NativeMethodInfoPtr_add_destroyed_Public_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, 100663809);
			BaseRuntimePanel.NativeMethodInfoPtr_remove_destroyed_Public_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, 100663810);
			BaseRuntimePanel.NativeMethodInfoPtr__ctor_Protected_Void_ScriptableObject_EventDispatcher_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, 100663811);
			BaseRuntimePanel.NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, 100663812);
			BaseRuntimePanel.NativeMethodInfoPtr_get_standardWorldSpaceShader_Internal_Virtual_get_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, 100663813);
			BaseRuntimePanel.NativeMethodInfoPtr_get_drawToCameras_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, 100663814);
			BaseRuntimePanel.NativeMethodInfoPtr_set_drawToCameras_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, 100663815);
			BaseRuntimePanel.NativeMethodInfoPtr_get_targetDisplay_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, 100663816);
			BaseRuntimePanel.NativeMethodInfoPtr_set_targetDisplay_Internal_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, 100663817);
			BaseRuntimePanel.NativeMethodInfoPtr_get_screenRenderingWidth_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, 100663818);
			BaseRuntimePanel.NativeMethodInfoPtr_get_screenRenderingHeight_Internal_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, 100663819);
			BaseRuntimePanel.NativeMethodInfoPtr_Repaint_Public_Virtual_Void_Event_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, 100663820);
			BaseRuntimePanel.NativeMethodInfoPtr_get_screenToPanelSpace_Public_get_Func_2_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, 100663821);
			BaseRuntimePanel.NativeMethodInfoPtr_set_screenToPanelSpace_Public_set_Void_Func_2_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, 100663822);
			BaseRuntimePanel.NativeMethodInfoPtr_ScreenToPanel_Internal_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, 100663823);
			BaseRuntimePanel.NativeMethodInfoPtr_ScreenToPanel_Internal_Boolean_Vector2_Vector2_byref_Vector2_byref_Vector2_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, 100663824);
			BaseRuntimePanel.NativeMethodInfoPtr_AssignPanelToComponents_Private_Void_BaseRuntimePanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, 100663825);
			BaseRuntimePanel.NativeMethodInfoPtr_PointerLeavesPanel_Internal_Void_Int32_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, 100663826);
			BaseRuntimePanel.NativeMethodInfoPtr_PointerEntersPanel_Internal_Void_Int32_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, 100663827);
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x000172F8 File Offset: 0x000154F8
		public BaseRuntimePanel(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x0600049B RID: 1179 RVA: 0x00017304 File Offset: 0x00015504
		// (set) Token: 0x0600049C RID: 1180 RVA: 0x00017338 File Offset: 0x00015538
		public unsafe GameObject m_SelectableGameObject
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseRuntimePanel.NativeFieldInfoPtr_m_SelectableGameObject);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseRuntimePanel.NativeFieldInfoPtr_m_SelectableGameObject), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x0600049D RID: 1181 RVA: 0x00017360 File Offset: 0x00015560
		// (set) Token: 0x0600049E RID: 1182 RVA: 0x0001737E File Offset: 0x0001557E
		public unsafe static int s_CurrentRuntimePanelCounter
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(BaseRuntimePanel.NativeFieldInfoPtr_s_CurrentRuntimePanelCounter, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseRuntimePanel.NativeFieldInfoPtr_s_CurrentRuntimePanelCounter, (void*)(&value));
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x0600049F RID: 1183 RVA: 0x00017390 File Offset: 0x00015590
		// (set) Token: 0x060004A0 RID: 1184 RVA: 0x000173B8 File Offset: 0x000155B8
		public unsafe int m_RuntimePanelCreationIndex
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseRuntimePanel.NativeFieldInfoPtr_m_RuntimePanelCreationIndex);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseRuntimePanel.NativeFieldInfoPtr_m_RuntimePanelCreationIndex)) = value;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060004A1 RID: 1185 RVA: 0x000173DC File Offset: 0x000155DC
		// (set) Token: 0x060004A2 RID: 1186 RVA: 0x00017404 File Offset: 0x00015604
		public unsafe float m_SortingPriority
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseRuntimePanel.NativeFieldInfoPtr_m_SortingPriority);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseRuntimePanel.NativeFieldInfoPtr_m_SortingPriority)) = value;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x00017428 File Offset: 0x00015628
		// (set) Token: 0x060004A4 RID: 1188 RVA: 0x0001745C File Offset: 0x0001565C
		public unsafe Action destroyed
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseRuntimePanel.NativeFieldInfoPtr_destroyed);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseRuntimePanel.NativeFieldInfoPtr_destroyed), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x00017484 File Offset: 0x00015684
		// (set) Token: 0x060004A6 RID: 1190 RVA: 0x000174B8 File Offset: 0x000156B8
		public unsafe Shader m_StandardWorldSpaceShader
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseRuntimePanel.NativeFieldInfoPtr_m_StandardWorldSpaceShader);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseRuntimePanel.NativeFieldInfoPtr_m_StandardWorldSpaceShader), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x000174E0 File Offset: 0x000156E0
		// (set) Token: 0x060004A8 RID: 1192 RVA: 0x00017508 File Offset: 0x00015708
		public unsafe bool m_DrawToCameras
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseRuntimePanel.NativeFieldInfoPtr_m_DrawToCameras);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseRuntimePanel.NativeFieldInfoPtr_m_DrawToCameras)) = value;
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060004A9 RID: 1193 RVA: 0x0001752C File Offset: 0x0001572C
		// (set) Token: 0x060004AA RID: 1194 RVA: 0x00017560 File Offset: 0x00015760
		public unsafe RenderTexture targetTexture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseRuntimePanel.NativeFieldInfoPtr_targetTexture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<RenderTexture>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseRuntimePanel.NativeFieldInfoPtr_targetTexture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060004AB RID: 1195 RVA: 0x00017588 File Offset: 0x00015788
		// (set) Token: 0x060004AC RID: 1196 RVA: 0x000175B0 File Offset: 0x000157B0
		public unsafe Matrix4x4 panelToWorld
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseRuntimePanel.NativeFieldInfoPtr_panelToWorld);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseRuntimePanel.NativeFieldInfoPtr_panelToWorld)) = value;
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060004AD RID: 1197 RVA: 0x000175D4 File Offset: 0x000157D4
		// (set) Token: 0x060004AE RID: 1198 RVA: 0x000175FC File Offset: 0x000157FC
		public new unsafe int field_Private_Int32_0
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseRuntimePanel.NativeFieldInfoPtr_field_Private_Int32_0);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseRuntimePanel.NativeFieldInfoPtr_field_Private_Int32_0)) = value;
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x00017620 File Offset: 0x00015820
		// (set) Token: 0x060004B0 RID: 1200 RVA: 0x0001764B File Offset: 0x0001584B
		public unsafe static Func<Vector2, Vector2> DefaultScreenToPanelSpace
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(BaseRuntimePanel.NativeFieldInfoPtr_DefaultScreenToPanelSpace, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Vector2, Vector2>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(BaseRuntimePanel.NativeFieldInfoPtr_DefaultScreenToPanelSpace, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x00017660 File Offset: 0x00015860
		// (set) Token: 0x060004B2 RID: 1202 RVA: 0x00017694 File Offset: 0x00015894
		public unsafe Func<Vector2, Vector2> m_ScreenToPanelSpace
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseRuntimePanel.NativeFieldInfoPtr_m_ScreenToPanelSpace);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Vector2, Vector2>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(BaseRuntimePanel.NativeFieldInfoPtr_m_ScreenToPanelSpace), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400032F RID: 815
		private static readonly IntPtr NativeFieldInfoPtr_m_SelectableGameObject;

		// Token: 0x04000330 RID: 816
		private static readonly IntPtr NativeFieldInfoPtr_s_CurrentRuntimePanelCounter;

		// Token: 0x04000331 RID: 817
		private static readonly IntPtr NativeFieldInfoPtr_m_RuntimePanelCreationIndex;

		// Token: 0x04000332 RID: 818
		private static readonly IntPtr NativeFieldInfoPtr_m_SortingPriority;

		// Token: 0x04000333 RID: 819
		private static readonly IntPtr NativeFieldInfoPtr_destroyed;

		// Token: 0x04000334 RID: 820
		private static readonly IntPtr NativeFieldInfoPtr_m_StandardWorldSpaceShader;

		// Token: 0x04000335 RID: 821
		private static readonly IntPtr NativeFieldInfoPtr_m_DrawToCameras;

		// Token: 0x04000336 RID: 822
		private static readonly IntPtr NativeFieldInfoPtr_targetTexture;

		// Token: 0x04000337 RID: 823
		private static readonly IntPtr NativeFieldInfoPtr_panelToWorld;

		// Token: 0x04000338 RID: 824
		private static readonly IntPtr NativeFieldInfoPtr_field_Private_Int32_0;

		// Token: 0x04000339 RID: 825
		private static readonly IntPtr NativeFieldInfoPtr_DefaultScreenToPanelSpace;

		// Token: 0x0400033A RID: 826
		private static readonly IntPtr NativeFieldInfoPtr_m_ScreenToPanelSpace;

		// Token: 0x0400033B RID: 827
		private static readonly IntPtr NativeMethodInfoPtr_get_selectableGameObject_Public_Virtual_Final_New_get_GameObject_0;

		// Token: 0x0400033C RID: 828
		private static readonly IntPtr NativeMethodInfoPtr_set_selectableGameObject_Public_Virtual_Final_New_set_Void_GameObject_0;

		// Token: 0x0400033D RID: 829
		private static readonly IntPtr NativeMethodInfoPtr_get_sortingPriority_Public_get_Single_0;

		// Token: 0x0400033E RID: 830
		private static readonly IntPtr NativeMethodInfoPtr_set_sortingPriority_Public_set_Void_Single_0;

		// Token: 0x0400033F RID: 831
		private static readonly IntPtr NativeMethodInfoPtr_add_destroyed_Public_add_Void_Action_0;

		// Token: 0x04000340 RID: 832
		private static readonly IntPtr NativeMethodInfoPtr_remove_destroyed_Public_rem_Void_Action_0;

		// Token: 0x04000341 RID: 833
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_ScriptableObject_EventDispatcher_0;

		// Token: 0x04000342 RID: 834
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Protected_Virtual_Void_Boolean_0;

		// Token: 0x04000343 RID: 835
		private static readonly IntPtr NativeMethodInfoPtr_get_standardWorldSpaceShader_Internal_Virtual_get_Shader_0;

		// Token: 0x04000344 RID: 836
		private static readonly IntPtr NativeMethodInfoPtr_get_drawToCameras_Internal_get_Boolean_0;

		// Token: 0x04000345 RID: 837
		private static readonly IntPtr NativeMethodInfoPtr_set_drawToCameras_Internal_set_Void_Boolean_0;

		// Token: 0x04000346 RID: 838
		private static readonly IntPtr NativeMethodInfoPtr_get_targetDisplay_Internal_get_Int32_0;

		// Token: 0x04000347 RID: 839
		private static readonly IntPtr NativeMethodInfoPtr_set_targetDisplay_Internal_set_Void_Int32_0;

		// Token: 0x04000348 RID: 840
		private static readonly IntPtr NativeMethodInfoPtr_get_screenRenderingWidth_Internal_get_Int32_0;

		// Token: 0x04000349 RID: 841
		private static readonly IntPtr NativeMethodInfoPtr_get_screenRenderingHeight_Internal_get_Int32_0;

		// Token: 0x0400034A RID: 842
		private static readonly IntPtr NativeMethodInfoPtr_Repaint_Public_Virtual_Void_Event_0;

		// Token: 0x0400034B RID: 843
		private static readonly IntPtr NativeMethodInfoPtr_get_screenToPanelSpace_Public_get_Func_2_Vector2_Vector2_0;

		// Token: 0x0400034C RID: 844
		private static readonly IntPtr NativeMethodInfoPtr_set_screenToPanelSpace_Public_set_Void_Func_2_Vector2_Vector2_0;

		// Token: 0x0400034D RID: 845
		private static readonly IntPtr NativeMethodInfoPtr_ScreenToPanel_Internal_Vector2_Vector2_0;

		// Token: 0x0400034E RID: 846
		private static readonly IntPtr NativeMethodInfoPtr_ScreenToPanel_Internal_Boolean_Vector2_Vector2_byref_Vector2_byref_Vector2_Boolean_0;

		// Token: 0x0400034F RID: 847
		private static readonly IntPtr NativeMethodInfoPtr_AssignPanelToComponents_Private_Void_BaseRuntimePanel_0;

		// Token: 0x04000350 RID: 848
		private static readonly IntPtr NativeMethodInfoPtr_PointerLeavesPanel_Internal_Void_Int32_Vector2_0;

		// Token: 0x04000351 RID: 849
		private static readonly IntPtr NativeMethodInfoPtr_PointerEntersPanel_Internal_Void_Int32_Vector2_0;

		// Token: 0x0200005F RID: 95
		[ObfuscatedName("UnityEngine.UIElements.BaseRuntimePanel/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObUnique : Object
		{
			// Token: 0x060004B4 RID: 1204 RVA: 0x000176EC File Offset: 0x000158EC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<BaseRuntimePanel.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRuntimePanel.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060004B5 RID: 1205 RVA: 0x00017738 File Offset: 0x00015938
			[CallerCount(0)]
			public unsafe Vector2 __cctor_b__44_0(Vector2 p)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref p;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(BaseRuntimePanel.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__44_0_Internal_Vector2_Vector2_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060004B6 RID: 1206 RVA: 0x0001779C File Offset: 0x0001599C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObUnique()
			{
				Il2CppClassPointerStore<BaseRuntimePanel.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<BaseRuntimePanel>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<BaseRuntimePanel.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr);
				BaseRuntimePanel.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<BaseRuntimePanel.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, "<>9");
				BaseRuntimePanel.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRuntimePanel.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100663830);
				BaseRuntimePanel.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeMethodInfoPtr___cctor_b__44_0_Internal_Vector2_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<BaseRuntimePanel.ObjectCompilerGeneratedNPrivateSealedObUnique>.NativeClassPtr, 100663831);
			}

			// Token: 0x060004B7 RID: 1207 RVA: 0x000022B4 File Offset: 0x000004B4
			public ObjectCompilerGeneratedNPrivateSealedObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000164 RID: 356
			// (get) Token: 0x060004B8 RID: 1208 RVA: 0x00017804 File Offset: 0x00015A04
			// (set) Token: 0x060004B9 RID: 1209 RVA: 0x0001782F File Offset: 0x00015A2F
			public unsafe static BaseRuntimePanel.ObjectCompilerGeneratedNPrivateSealedObUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(BaseRuntimePanel.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<BaseRuntimePanel.ObjectCompilerGeneratedNPrivateSealedObUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(BaseRuntimePanel.ObjectCompilerGeneratedNPrivateSealedObUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000352 RID: 850
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000353 RID: 851
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000354 RID: 852
			private static readonly IntPtr NativeMethodInfoPtr___cctor_b__44_0_Internal_Vector2_Vector2_0;
		}

		// Token: 0x02000060 RID: 96
		[Serializable]
		public sealed class <>c
		{
		}
	}
}
