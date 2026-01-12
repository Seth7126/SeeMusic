using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem;
using Il2CppSystem.Reflection;

namespace UnityEngine.UIElements
{
	// Token: 0x02000206 RID: 518
	public static class MouseEventsHelper : Object
	{
		// Token: 0x06001AE1 RID: 6881 RVA: 0x0007FF0C File Offset: 0x0007E10C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 650935, RefRangeEnd = 650938, XrefRangeStart = 650886, XrefRangeEnd = 650935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SendEnterLeave<TLeaveEvent, TEnterEvent>(VisualElement previousTopElementUnderMouse, VisualElement currentTopElementUnderMouse, IMouseEvent triggerEvent, Vector2 mousePosition) where TLeaveEvent : MouseEventBase<TLeaveEvent>, new() where TEnterEvent : MouseEventBase<TEnterEvent>, new()
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(previousTopElementUnderMouse);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(currentTopElementUnderMouse);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(triggerEvent);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mousePosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseEventsHelper.MethodInfoStoreGeneric_SendEnterLeave_Internal_Static_Void_VisualElement_VisualElement_IMouseEvent_Vector2_0<TLeaveEvent, TEnterEvent>.Pointer, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AE2 RID: 6882 RVA: 0x0007FF9C File Offset: 0x0007E19C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 650961, RefRangeEnd = 650964, XrefRangeStart = 650938, XrefRangeEnd = 650961, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SendMouseOverMouseOut(VisualElement previousTopElementUnderMouse, VisualElement currentTopElementUnderMouse, IMouseEvent triggerEvent, Vector2 mousePosition)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(previousTopElementUnderMouse);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(currentTopElementUnderMouse);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(triggerEvent);
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref mousePosition;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseEventsHelper.NativeMethodInfoPtr_SendMouseOverMouseOut_Internal_Static_Void_VisualElement_VisualElement_IMouseEvent_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AE3 RID: 6883 RVA: 0x0008002C File Offset: 0x0007E22C
		// Note: this type is marked as 'beforefieldinit'.
		static MouseEventsHelper()
		{
			Il2CppClassPointerStore<MouseEventsHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "MouseEventsHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MouseEventsHelper>.NativeClassPtr);
			MouseEventsHelper.NativeMethodInfoPtr_SendEnterLeave_Internal_Static_Void_VisualElement_VisualElement_IMouseEvent_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseEventsHelper>.NativeClassPtr, 100666423);
			MouseEventsHelper.NativeMethodInfoPtr_SendMouseOverMouseOut_Internal_Static_Void_VisualElement_VisualElement_IMouseEvent_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseEventsHelper>.NativeClassPtr, 100666424);
		}

		// Token: 0x06001AE4 RID: 6884 RVA: 0x000022B4 File Offset: 0x000004B4
		public MouseEventsHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001285 RID: 4741
		private static readonly IntPtr NativeMethodInfoPtr_SendEnterLeave_Internal_Static_Void_VisualElement_VisualElement_IMouseEvent_Vector2_0;

		// Token: 0x04001286 RID: 4742
		private static readonly IntPtr NativeMethodInfoPtr_SendMouseOverMouseOut_Internal_Static_Void_VisualElement_VisualElement_IMouseEvent_Vector2_0;

		// Token: 0x02000207 RID: 519
		private sealed class MethodInfoStoreGeneric_SendEnterLeave_Internal_Static_Void_VisualElement_VisualElement_IMouseEvent_Vector2_0<TLeaveEvent, TEnterEvent>
		{
			// Token: 0x04001287 RID: 4743
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(MouseEventsHelper.NativeMethodInfoPtr_SendEnterLeave_Internal_Static_Void_VisualElement_VisualElement_IMouseEvent_Vector2_0, Il2CppClassPointerStore<MouseEventsHelper>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[]
			{
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TLeaveEvent>.NativeClassPtr)),
				Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<TEnterEvent>.NativeClassPtr))
			}))));
		}
	}
}
