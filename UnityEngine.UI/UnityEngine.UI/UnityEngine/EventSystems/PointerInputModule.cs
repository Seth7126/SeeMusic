using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine.EventSystems
{
	// Token: 0x020000C5 RID: 197
	public class PointerInputModule : BaseInputModule
	{
		// Token: 0x06000CA2 RID: 3234 RVA: 0x00040BA4 File Offset: 0x0003EDA4
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 1006570, RefRangeEnd = 1006577, XrefRangeStart = 1006565, XrefRangeEnd = 1006570, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetPointerData(int id, out PointerEventData data, bool create)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref create;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(PointerInputModule.NativeMethodInfoPtr_GetPointerData_Protected_Boolean_Int32_byref_PointerEventData_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			IntPtr intPtr4 = intPtr;
			data = ((intPtr4 == 0) ? null : new PointerEventData(intPtr4));
			return *IL2CPP.il2cpp_object_unbox(intPtr2);
		}

		// Token: 0x06000CA3 RID: 3235 RVA: 0x00040C48 File Offset: 0x0003EE48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006577, XrefRangeEnd = 1006581, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RemovePointerData(PointerEventData data)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerInputModule.NativeMethodInfoPtr_RemovePointerData_Protected_Void_PointerEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CA4 RID: 3236 RVA: 0x00040CA4 File Offset: 0x0003EEA4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1006610, RefRangeEnd = 1006612, XrefRangeStart = 1006581, XrefRangeEnd = 1006610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PointerEventData GetTouchPointerEventData(Touch input, out bool pressed, out bool released)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref input;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &pressed;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = &released;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerInputModule.NativeMethodInfoPtr_GetTouchPointerEventData_Protected_PointerEventData_Touch_byref_Boolean_byref_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PointerEventData>(intPtr3) : null;
		}

		// Token: 0x06000CA5 RID: 3237 RVA: 0x00040D34 File Offset: 0x0003EF34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006612, XrefRangeEnd = 1006614, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CopyFromTo(PointerEventData from, PointerEventData to)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(from);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(to);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerInputModule.NativeMethodInfoPtr_CopyFromTo_Protected_Void_PointerEventData_PointerEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CA6 RID: 3238 RVA: 0x00040DA8 File Offset: 0x0003EFA8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1006616, RefRangeEnd = 1006619, XrefRangeStart = 1006614, XrefRangeEnd = 1006616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PointerEventData.FramePressState StateForMouseButton(int buttonId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref buttonId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerInputModule.NativeMethodInfoPtr_StateForMouseButton_Protected_FramePressState_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CA7 RID: 3239 RVA: 0x00040E0C File Offset: 0x0003F00C
		[CallerCount(0)]
		public unsafe virtual PointerInputModule.MouseState GetMousePointerEventData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PointerInputModule.NativeMethodInfoPtr_GetMousePointerEventData_Protected_Virtual_New_MouseState_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<PointerInputModule.MouseState>(intPtr3) : null;
		}

		// Token: 0x06000CA8 RID: 3240 RVA: 0x00040E70 File Offset: 0x0003F070
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006619, XrefRangeEnd = 1006647, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual PointerInputModule.MouseState GetMousePointerEventData(int id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PointerInputModule.NativeMethodInfoPtr_GetMousePointerEventData_Protected_Virtual_New_MouseState_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PointerInputModule.MouseState>(intPtr3) : null;
			}
		}

		// Token: 0x06000CA9 RID: 3241 RVA: 0x00040EE4 File Offset: 0x0003F0E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006647, XrefRangeEnd = 1006648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PointerEventData GetLastPointerEventData(int id)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref id;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerInputModule.NativeMethodInfoPtr_GetLastPointerEventData_Protected_PointerEventData_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PointerEventData>(intPtr3) : null;
			}
		}

		// Token: 0x06000CAA RID: 3242 RVA: 0x00040F4C File Offset: 0x0003F14C
		[CallerCount(0)]
		public unsafe static bool ShouldStartDrag(Vector2 pressPos, Vector2 currentPos, float threshold, bool useDragThreshold)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pressPos;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref currentPos;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref threshold;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref useDragThreshold;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerInputModule.NativeMethodInfoPtr_ShouldStartDrag_Private_Static_Boolean_Vector2_Vector2_Single_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000CAB RID: 3243 RVA: 0x00040FD8 File Offset: 0x0003F1D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006648, XrefRangeEnd = 1006652, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ProcessMove(PointerEventData pointerEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pointerEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PointerInputModule.NativeMethodInfoPtr_ProcessMove_Protected_Virtual_New_Void_PointerEventData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CAC RID: 3244 RVA: 0x0004103C File Offset: 0x0003F23C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006652, XrefRangeEnd = 1006687, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual void ProcessDrag(PointerEventData pointerEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pointerEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PointerInputModule.NativeMethodInfoPtr_ProcessDrag_Protected_Virtual_New_Void_PointerEventData_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000CAD RID: 3245 RVA: 0x000410A0 File Offset: 0x0003F2A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006687, XrefRangeEnd = 1006689, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsPointerOverGameObject(int pointerId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PointerInputModule.NativeMethodInfoPtr_IsPointerOverGameObject_Public_Virtual_Boolean_Int32_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000CAE RID: 3246 RVA: 0x00041110 File Offset: 0x0003F310
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1006711, RefRangeEnd = 1006713, XrefRangeStart = 1006689, XrefRangeEnd = 1006711, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ClearSelection()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerInputModule.NativeMethodInfoPtr_ClearSelection_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CAF RID: 3247 RVA: 0x00041154 File Offset: 0x0003F354
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006713, XrefRangeEnd = 1006744, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string ToString()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), PointerInputModule.NativeMethodInfoPtr_ToString_Public_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x000411AC File Offset: 0x0003F3AC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1006755, RefRangeEnd = 1006760, XrefRangeStart = 1006744, XrefRangeEnd = 1006755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeselectIfSelectionChanged(GameObject currentOverGo, BaseEventData pointerEvent)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(currentOverGo);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(pointerEvent);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerInputModule.NativeMethodInfoPtr_DeselectIfSelectionChanged_Protected_Void_GameObject_BaseEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x00041220 File Offset: 0x0003F420
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1006788, RefRangeEnd = 1006790, XrefRangeStart = 1006760, XrefRangeEnd = 1006788, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PointerInputModule()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PointerInputModule>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerInputModule.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000CB2 RID: 3250 RVA: 0x0004126C File Offset: 0x0003F46C
		// Note: this type is marked as 'beforefieldinit'.
		static PointerInputModule()
		{
			Il2CppClassPointerStore<PointerInputModule>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UI.dll", "UnityEngine.EventSystems", "PointerInputModule");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PointerInputModule>.NativeClassPtr);
			PointerInputModule.NativeFieldInfoPtr_kMouseLeftId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerInputModule>.NativeClassPtr, "kMouseLeftId");
			PointerInputModule.NativeFieldInfoPtr_kMouseRightId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerInputModule>.NativeClassPtr, "kMouseRightId");
			PointerInputModule.NativeFieldInfoPtr_kMouseMiddleId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerInputModule>.NativeClassPtr, "kMouseMiddleId");
			PointerInputModule.NativeFieldInfoPtr_kFakeTouchesId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerInputModule>.NativeClassPtr, "kFakeTouchesId");
			PointerInputModule.NativeFieldInfoPtr_m_PointerData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerInputModule>.NativeClassPtr, "m_PointerData");
			PointerInputModule.NativeFieldInfoPtr_m_MouseState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerInputModule>.NativeClassPtr, "m_MouseState");
			PointerInputModule.NativeMethodInfoPtr_GetPointerData_Protected_Boolean_Int32_byref_PointerEventData_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerInputModule>.NativeClassPtr, 100665046);
			PointerInputModule.NativeMethodInfoPtr_RemovePointerData_Protected_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerInputModule>.NativeClassPtr, 100665047);
			PointerInputModule.NativeMethodInfoPtr_GetTouchPointerEventData_Protected_PointerEventData_Touch_byref_Boolean_byref_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerInputModule>.NativeClassPtr, 100665048);
			PointerInputModule.NativeMethodInfoPtr_CopyFromTo_Protected_Void_PointerEventData_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerInputModule>.NativeClassPtr, 100665049);
			PointerInputModule.NativeMethodInfoPtr_StateForMouseButton_Protected_FramePressState_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerInputModule>.NativeClassPtr, 100665050);
			PointerInputModule.NativeMethodInfoPtr_GetMousePointerEventData_Protected_Virtual_New_MouseState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerInputModule>.NativeClassPtr, 100665051);
			PointerInputModule.NativeMethodInfoPtr_GetMousePointerEventData_Protected_Virtual_New_MouseState_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerInputModule>.NativeClassPtr, 100665052);
			PointerInputModule.NativeMethodInfoPtr_GetLastPointerEventData_Protected_PointerEventData_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerInputModule>.NativeClassPtr, 100665053);
			PointerInputModule.NativeMethodInfoPtr_ShouldStartDrag_Private_Static_Boolean_Vector2_Vector2_Single_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerInputModule>.NativeClassPtr, 100665054);
			PointerInputModule.NativeMethodInfoPtr_ProcessMove_Protected_Virtual_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerInputModule>.NativeClassPtr, 100665055);
			PointerInputModule.NativeMethodInfoPtr_ProcessDrag_Protected_Virtual_New_Void_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerInputModule>.NativeClassPtr, 100665056);
			PointerInputModule.NativeMethodInfoPtr_IsPointerOverGameObject_Public_Virtual_Boolean_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerInputModule>.NativeClassPtr, 100665057);
			PointerInputModule.NativeMethodInfoPtr_ClearSelection_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerInputModule>.NativeClassPtr, 100665058);
			PointerInputModule.NativeMethodInfoPtr_ToString_Public_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerInputModule>.NativeClassPtr, 100665059);
			PointerInputModule.NativeMethodInfoPtr_DeselectIfSelectionChanged_Protected_Void_GameObject_BaseEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerInputModule>.NativeClassPtr, 100665060);
			PointerInputModule.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerInputModule>.NativeClassPtr, 100665061);
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x00041454 File Offset: 0x0003F654
		public PointerInputModule(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x06000CB4 RID: 3252 RVA: 0x00041460 File Offset: 0x0003F660
		// (set) Token: 0x06000CB5 RID: 3253 RVA: 0x0004147E File Offset: 0x0003F67E
		public unsafe static int kMouseLeftId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(PointerInputModule.NativeFieldInfoPtr_kMouseLeftId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PointerInputModule.NativeFieldInfoPtr_kMouseLeftId, (void*)(&value));
			}
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06000CB6 RID: 3254 RVA: 0x00041490 File Offset: 0x0003F690
		// (set) Token: 0x06000CB7 RID: 3255 RVA: 0x000414AE File Offset: 0x0003F6AE
		public unsafe static int kMouseRightId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(PointerInputModule.NativeFieldInfoPtr_kMouseRightId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PointerInputModule.NativeFieldInfoPtr_kMouseRightId, (void*)(&value));
			}
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06000CB8 RID: 3256 RVA: 0x000414C0 File Offset: 0x0003F6C0
		// (set) Token: 0x06000CB9 RID: 3257 RVA: 0x000414DE File Offset: 0x0003F6DE
		public unsafe static int kMouseMiddleId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(PointerInputModule.NativeFieldInfoPtr_kMouseMiddleId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PointerInputModule.NativeFieldInfoPtr_kMouseMiddleId, (void*)(&value));
			}
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06000CBA RID: 3258 RVA: 0x000414F0 File Offset: 0x0003F6F0
		// (set) Token: 0x06000CBB RID: 3259 RVA: 0x0004150E File Offset: 0x0003F70E
		public unsafe static int kFakeTouchesId
		{
			get
			{
				int num;
				IL2CPP.il2cpp_field_static_get_value(PointerInputModule.NativeFieldInfoPtr_kFakeTouchesId, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(PointerInputModule.NativeFieldInfoPtr_kFakeTouchesId, (void*)(&value));
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06000CBC RID: 3260 RVA: 0x00041520 File Offset: 0x0003F720
		// (set) Token: 0x06000CBD RID: 3261 RVA: 0x00041554 File Offset: 0x0003F754
		public unsafe Dictionary<int, PointerEventData> m_PointerData
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerInputModule.NativeFieldInfoPtr_m_PointerData);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Dictionary<int, PointerEventData>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerInputModule.NativeFieldInfoPtr_m_PointerData), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x06000CBE RID: 3262 RVA: 0x0004157C File Offset: 0x0003F77C
		// (set) Token: 0x06000CBF RID: 3263 RVA: 0x000415B0 File Offset: 0x0003F7B0
		public unsafe PointerInputModule.MouseState m_MouseState
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerInputModule.NativeFieldInfoPtr_m_MouseState);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<PointerInputModule.MouseState>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerInputModule.NativeFieldInfoPtr_m_MouseState), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040009E6 RID: 2534
		private static readonly IntPtr NativeFieldInfoPtr_kMouseLeftId;

		// Token: 0x040009E7 RID: 2535
		private static readonly IntPtr NativeFieldInfoPtr_kMouseRightId;

		// Token: 0x040009E8 RID: 2536
		private static readonly IntPtr NativeFieldInfoPtr_kMouseMiddleId;

		// Token: 0x040009E9 RID: 2537
		private static readonly IntPtr NativeFieldInfoPtr_kFakeTouchesId;

		// Token: 0x040009EA RID: 2538
		private static readonly IntPtr NativeFieldInfoPtr_m_PointerData;

		// Token: 0x040009EB RID: 2539
		private static readonly IntPtr NativeFieldInfoPtr_m_MouseState;

		// Token: 0x040009EC RID: 2540
		private static readonly IntPtr NativeMethodInfoPtr_GetPointerData_Protected_Boolean_Int32_byref_PointerEventData_Boolean_0;

		// Token: 0x040009ED RID: 2541
		private static readonly IntPtr NativeMethodInfoPtr_RemovePointerData_Protected_Void_PointerEventData_0;

		// Token: 0x040009EE RID: 2542
		private static readonly IntPtr NativeMethodInfoPtr_GetTouchPointerEventData_Protected_PointerEventData_Touch_byref_Boolean_byref_Boolean_0;

		// Token: 0x040009EF RID: 2543
		private static readonly IntPtr NativeMethodInfoPtr_CopyFromTo_Protected_Void_PointerEventData_PointerEventData_0;

		// Token: 0x040009F0 RID: 2544
		private static readonly IntPtr NativeMethodInfoPtr_StateForMouseButton_Protected_FramePressState_Int32_0;

		// Token: 0x040009F1 RID: 2545
		private static readonly IntPtr NativeMethodInfoPtr_GetMousePointerEventData_Protected_Virtual_New_MouseState_0;

		// Token: 0x040009F2 RID: 2546
		private static readonly IntPtr NativeMethodInfoPtr_GetMousePointerEventData_Protected_Virtual_New_MouseState_Int32_0;

		// Token: 0x040009F3 RID: 2547
		private static readonly IntPtr NativeMethodInfoPtr_GetLastPointerEventData_Protected_PointerEventData_Int32_0;

		// Token: 0x040009F4 RID: 2548
		private static readonly IntPtr NativeMethodInfoPtr_ShouldStartDrag_Private_Static_Boolean_Vector2_Vector2_Single_Boolean_0;

		// Token: 0x040009F5 RID: 2549
		private static readonly IntPtr NativeMethodInfoPtr_ProcessMove_Protected_Virtual_New_Void_PointerEventData_0;

		// Token: 0x040009F6 RID: 2550
		private static readonly IntPtr NativeMethodInfoPtr_ProcessDrag_Protected_Virtual_New_Void_PointerEventData_0;

		// Token: 0x040009F7 RID: 2551
		private static readonly IntPtr NativeMethodInfoPtr_IsPointerOverGameObject_Public_Virtual_Boolean_Int32_0;

		// Token: 0x040009F8 RID: 2552
		private static readonly IntPtr NativeMethodInfoPtr_ClearSelection_Protected_Void_0;

		// Token: 0x040009F9 RID: 2553
		private static readonly IntPtr NativeMethodInfoPtr_ToString_Public_Virtual_String_0;

		// Token: 0x040009FA RID: 2554
		private static readonly IntPtr NativeMethodInfoPtr_DeselectIfSelectionChanged_Protected_Void_GameObject_BaseEventData_0;

		// Token: 0x040009FB RID: 2555
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;

		// Token: 0x020000C6 RID: 198
		public class ButtonState : Object
		{
			// Token: 0x1700042B RID: 1067
			// (get) Token: 0x06000CC0 RID: 3264 RVA: 0x000415D8 File Offset: 0x0003F7D8
			// (set) Token: 0x06000CC1 RID: 3265 RVA: 0x00041630 File Offset: 0x0003F830
			public unsafe PointerInputModule.MouseButtonEventData eventData
			{
				[CallerCount(11)]
				[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerInputModule.ButtonState.NativeMethodInfoPtr_get_eventData_Public_get_MouseButtonEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<PointerInputModule.MouseButtonEventData>(intPtr3) : null;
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
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerInputModule.ButtonState.NativeMethodInfoPtr_set_eventData_Public_set_Void_MouseButtonEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x1700042C RID: 1068
			// (get) Token: 0x06000CC2 RID: 3266 RVA: 0x0004168C File Offset: 0x0003F88C
			// (set) Token: 0x06000CC3 RID: 3267 RVA: 0x000416DC File Offset: 0x0003F8DC
			public unsafe PointerEventData.InputButton button
			{
				[CallerCount(0)]
				get
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IntPtr* ptr = null;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerInputModule.ButtonState.NativeMethodInfoPtr_get_button_Public_get_InputButton_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
				[CallerCount(4)]
				[CachedScanResults(RefRangeStart = 277378, RefRangeEnd = 277382, XrefRangeStart = 277378, XrefRangeEnd = 277382, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
				set
				{
					IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					checked
					{
						IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
						*ptr = ref value;
						IntPtr intPtr2;
						IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerInputModule.ButtonState.NativeMethodInfoPtr_set_button_Public_set_Void_InputButton_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
						Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					}
				}
			}

			// Token: 0x06000CC4 RID: 3268 RVA: 0x00041730 File Offset: 0x0003F930
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ButtonState()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PointerInputModule.ButtonState>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerInputModule.ButtonState.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000CC5 RID: 3269 RVA: 0x0004177C File Offset: 0x0003F97C
			// Note: this type is marked as 'beforefieldinit'.
			static ButtonState()
			{
				Il2CppClassPointerStore<PointerInputModule.ButtonState>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PointerInputModule>.NativeClassPtr, "ButtonState");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PointerInputModule.ButtonState>.NativeClassPtr);
				PointerInputModule.ButtonState.NativeFieldInfoPtr_m_Button = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerInputModule.ButtonState>.NativeClassPtr, "m_Button");
				PointerInputModule.ButtonState.NativeFieldInfoPtr_m_EventData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerInputModule.ButtonState>.NativeClassPtr, "m_EventData");
				PointerInputModule.ButtonState.NativeMethodInfoPtr_get_eventData_Public_get_MouseButtonEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerInputModule.ButtonState>.NativeClassPtr, 100665062);
				PointerInputModule.ButtonState.NativeMethodInfoPtr_set_eventData_Public_set_Void_MouseButtonEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerInputModule.ButtonState>.NativeClassPtr, 100665063);
				PointerInputModule.ButtonState.NativeMethodInfoPtr_get_button_Public_get_InputButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerInputModule.ButtonState>.NativeClassPtr, 100665064);
				PointerInputModule.ButtonState.NativeMethodInfoPtr_set_button_Public_set_Void_InputButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerInputModule.ButtonState>.NativeClassPtr, 100665065);
				PointerInputModule.ButtonState.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerInputModule.ButtonState>.NativeClassPtr, 100665066);
			}

			// Token: 0x06000CC6 RID: 3270 RVA: 0x000025B8 File Offset: 0x000007B8
			public ButtonState(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000429 RID: 1065
			// (get) Token: 0x06000CC7 RID: 3271 RVA: 0x00041834 File Offset: 0x0003FA34
			// (set) Token: 0x06000CC8 RID: 3272 RVA: 0x0004185C File Offset: 0x0003FA5C
			public unsafe PointerEventData.InputButton m_Button
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerInputModule.ButtonState.NativeFieldInfoPtr_m_Button);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerInputModule.ButtonState.NativeFieldInfoPtr_m_Button)) = value;
				}
			}

			// Token: 0x1700042A RID: 1066
			// (get) Token: 0x06000CC9 RID: 3273 RVA: 0x00041880 File Offset: 0x0003FA80
			// (set) Token: 0x06000CCA RID: 3274 RVA: 0x000418B4 File Offset: 0x0003FAB4
			public unsafe PointerInputModule.MouseButtonEventData m_EventData
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerInputModule.ButtonState.NativeFieldInfoPtr_m_EventData);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PointerInputModule.MouseButtonEventData>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerInputModule.ButtonState.NativeFieldInfoPtr_m_EventData), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040009FC RID: 2556
			private static readonly IntPtr NativeFieldInfoPtr_m_Button;

			// Token: 0x040009FD RID: 2557
			private static readonly IntPtr NativeFieldInfoPtr_m_EventData;

			// Token: 0x040009FE RID: 2558
			private static readonly IntPtr NativeMethodInfoPtr_get_eventData_Public_get_MouseButtonEventData_0;

			// Token: 0x040009FF RID: 2559
			private static readonly IntPtr NativeMethodInfoPtr_set_eventData_Public_set_Void_MouseButtonEventData_0;

			// Token: 0x04000A00 RID: 2560
			private static readonly IntPtr NativeMethodInfoPtr_get_button_Public_get_InputButton_0;

			// Token: 0x04000A01 RID: 2561
			private static readonly IntPtr NativeMethodInfoPtr_set_button_Public_set_Void_InputButton_0;

			// Token: 0x04000A02 RID: 2562
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000C7 RID: 199
		public class MouseState : Object
		{
			// Token: 0x06000CCB RID: 3275 RVA: 0x000418DC File Offset: 0x0003FADC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006516, XrefRangeEnd = 1006520, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool AnyPressesThisFrame()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerInputModule.MouseState.NativeMethodInfoPtr_AnyPressesThisFrame_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000CCC RID: 3276 RVA: 0x0004192C File Offset: 0x0003FB2C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006520, XrefRangeEnd = 1006524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool AnyReleasesThisFrame()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerInputModule.MouseState.NativeMethodInfoPtr_AnyReleasesThisFrame_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000CCD RID: 3277 RVA: 0x0004197C File Offset: 0x0003FB7C
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 1006543, RefRangeEnd = 1006553, XrefRangeStart = 1006524, XrefRangeEnd = 1006543, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe PointerInputModule.ButtonState GetButtonState(PointerEventData.InputButton button)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref button;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerInputModule.MouseState.NativeMethodInfoPtr_GetButtonState_Public_ButtonState_InputButton_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<PointerInputModule.ButtonState>(intPtr3) : null;
				}
			}

			// Token: 0x06000CCE RID: 3278 RVA: 0x000419E4 File Offset: 0x0003FBE4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006553, XrefRangeEnd = 1006556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SetButtonState(PointerEventData.InputButton button, PointerEventData.FramePressState stateForMouseButton, PointerEventData data)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref button;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref stateForMouseButton;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerInputModule.MouseState.NativeMethodInfoPtr_SetButtonState_Public_Void_InputButton_FramePressState_PointerEventData_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000CCF RID: 3279 RVA: 0x00041A64 File Offset: 0x0003FC64
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1006556, XrefRangeEnd = 1006565, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MouseState()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PointerInputModule.MouseState>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerInputModule.MouseState.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000CD0 RID: 3280 RVA: 0x00041AB0 File Offset: 0x0003FCB0
			// Note: this type is marked as 'beforefieldinit'.
			static MouseState()
			{
				Il2CppClassPointerStore<PointerInputModule.MouseState>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PointerInputModule>.NativeClassPtr, "MouseState");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PointerInputModule.MouseState>.NativeClassPtr);
				PointerInputModule.MouseState.NativeFieldInfoPtr_m_TrackedButtons = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerInputModule.MouseState>.NativeClassPtr, "m_TrackedButtons");
				PointerInputModule.MouseState.NativeMethodInfoPtr_AnyPressesThisFrame_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerInputModule.MouseState>.NativeClassPtr, 100665067);
				PointerInputModule.MouseState.NativeMethodInfoPtr_AnyReleasesThisFrame_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerInputModule.MouseState>.NativeClassPtr, 100665068);
				PointerInputModule.MouseState.NativeMethodInfoPtr_GetButtonState_Public_ButtonState_InputButton_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerInputModule.MouseState>.NativeClassPtr, 100665069);
				PointerInputModule.MouseState.NativeMethodInfoPtr_SetButtonState_Public_Void_InputButton_FramePressState_PointerEventData_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerInputModule.MouseState>.NativeClassPtr, 100665070);
				PointerInputModule.MouseState.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerInputModule.MouseState>.NativeClassPtr, 100665071);
			}

			// Token: 0x06000CD1 RID: 3281 RVA: 0x000025B8 File Offset: 0x000007B8
			public MouseState(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700042D RID: 1069
			// (get) Token: 0x06000CD2 RID: 3282 RVA: 0x00041B54 File Offset: 0x0003FD54
			// (set) Token: 0x06000CD3 RID: 3283 RVA: 0x00041B88 File Offset: 0x0003FD88
			public unsafe List<PointerInputModule.ButtonState> m_TrackedButtons
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerInputModule.MouseState.NativeFieldInfoPtr_m_TrackedButtons);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<List<PointerInputModule.ButtonState>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerInputModule.MouseState.NativeFieldInfoPtr_m_TrackedButtons), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000A03 RID: 2563
			private static readonly IntPtr NativeFieldInfoPtr_m_TrackedButtons;

			// Token: 0x04000A04 RID: 2564
			private static readonly IntPtr NativeMethodInfoPtr_AnyPressesThisFrame_Public_Boolean_0;

			// Token: 0x04000A05 RID: 2565
			private static readonly IntPtr NativeMethodInfoPtr_AnyReleasesThisFrame_Public_Boolean_0;

			// Token: 0x04000A06 RID: 2566
			private static readonly IntPtr NativeMethodInfoPtr_GetButtonState_Public_ButtonState_InputButton_0;

			// Token: 0x04000A07 RID: 2567
			private static readonly IntPtr NativeMethodInfoPtr_SetButtonState_Public_Void_InputButton_FramePressState_PointerEventData_0;

			// Token: 0x04000A08 RID: 2568
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x020000C8 RID: 200
		public class MouseButtonEventData : Object
		{
			// Token: 0x06000CD4 RID: 3284 RVA: 0x00041BB0 File Offset: 0x0003FDB0
			[CallerCount(0)]
			public unsafe bool PressedThisFrame()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerInputModule.MouseButtonEventData.NativeMethodInfoPtr_PressedThisFrame_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000CD5 RID: 3285 RVA: 0x00041C00 File Offset: 0x0003FE00
			[CallerCount(0)]
			public unsafe bool ReleasedThisFrame()
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerInputModule.MouseButtonEventData.NativeMethodInfoPtr_ReleasedThisFrame_Public_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x06000CD6 RID: 3286 RVA: 0x00041C50 File Offset: 0x0003FE50
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe MouseButtonEventData()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PointerInputModule.MouseButtonEventData>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerInputModule.MouseButtonEventData.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000CD7 RID: 3287 RVA: 0x00041C9C File Offset: 0x0003FE9C
			// Note: this type is marked as 'beforefieldinit'.
			static MouseButtonEventData()
			{
				Il2CppClassPointerStore<PointerInputModule.MouseButtonEventData>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<PointerInputModule>.NativeClassPtr, "MouseButtonEventData");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PointerInputModule.MouseButtonEventData>.NativeClassPtr);
				PointerInputModule.MouseButtonEventData.NativeFieldInfoPtr_buttonState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerInputModule.MouseButtonEventData>.NativeClassPtr, "buttonState");
				PointerInputModule.MouseButtonEventData.NativeFieldInfoPtr_buttonData = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerInputModule.MouseButtonEventData>.NativeClassPtr, "buttonData");
				PointerInputModule.MouseButtonEventData.NativeMethodInfoPtr_PressedThisFrame_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerInputModule.MouseButtonEventData>.NativeClassPtr, 100665072);
				PointerInputModule.MouseButtonEventData.NativeMethodInfoPtr_ReleasedThisFrame_Public_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerInputModule.MouseButtonEventData>.NativeClassPtr, 100665073);
				PointerInputModule.MouseButtonEventData.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerInputModule.MouseButtonEventData>.NativeClassPtr, 100665074);
			}

			// Token: 0x06000CD8 RID: 3288 RVA: 0x000025B8 File Offset: 0x000007B8
			public MouseButtonEventData(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700042E RID: 1070
			// (get) Token: 0x06000CD9 RID: 3289 RVA: 0x00041D2C File Offset: 0x0003FF2C
			// (set) Token: 0x06000CDA RID: 3290 RVA: 0x00041D54 File Offset: 0x0003FF54
			public unsafe PointerEventData.FramePressState buttonState
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerInputModule.MouseButtonEventData.NativeFieldInfoPtr_buttonState);
					return *intPtr;
				}
				set
				{
					*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerInputModule.MouseButtonEventData.NativeFieldInfoPtr_buttonState)) = value;
				}
			}

			// Token: 0x1700042F RID: 1071
			// (get) Token: 0x06000CDB RID: 3291 RVA: 0x00041D78 File Offset: 0x0003FF78
			// (set) Token: 0x06000CDC RID: 3292 RVA: 0x00041DAC File Offset: 0x0003FFAC
			public unsafe PointerEventData buttonData
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerInputModule.MouseButtonEventData.NativeFieldInfoPtr_buttonData);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<PointerEventData>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerInputModule.MouseButtonEventData.NativeFieldInfoPtr_buttonData), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000A09 RID: 2569
			private static readonly IntPtr NativeFieldInfoPtr_buttonState;

			// Token: 0x04000A0A RID: 2570
			private static readonly IntPtr NativeFieldInfoPtr_buttonData;

			// Token: 0x04000A0B RID: 2571
			private static readonly IntPtr NativeMethodInfoPtr_PressedThisFrame_Public_Boolean_0;

			// Token: 0x04000A0C RID: 2572
			private static readonly IntPtr NativeMethodInfoPtr_ReleasedThisFrame_Public_Boolean_0;

			// Token: 0x04000A0D RID: 2573
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}
	}
}
