using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x020001EB RID: 491
	public static class EventDispatchUtilities : Object
	{
		// Token: 0x060019D8 RID: 6616 RVA: 0x0007AD40 File Offset: 0x00078F40
		[CallerCount(9)]
		[CachedScanResults(RefRangeStart = 650100, RefRangeEnd = 650109, XrefRangeStart = 650021, XrefRangeEnd = 650100, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PropagateEvent(EventBase evt)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventDispatchUtilities.NativeMethodInfoPtr_PropagateEvent_Public_Static_Void_EventBase_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060019D9 RID: 6617 RVA: 0x0007AD8C File Offset: 0x00078F8C
		[CallerCount(7)]
		[CachedScanResults(RefRangeStart = 650127, RefRangeEnd = 650134, XrefRangeStart = 650109, XrefRangeEnd = 650127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PropagateToIMGUIContainer(VisualElement root, EventBase evt)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(root);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(evt);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventDispatchUtilities.NativeMethodInfoPtr_PropagateToIMGUIContainer_Internal_Static_Void_VisualElement_EventBase_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019DA RID: 6618 RVA: 0x0007ADF0 File Offset: 0x00078FF0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 650142, RefRangeEnd = 650144, XrefRangeStart = 650134, XrefRangeEnd = 650142, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ExecuteDefaultAction(EventBase evt, IPanel panel)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(panel);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EventDispatchUtilities.NativeMethodInfoPtr_ExecuteDefaultAction_Public_Static_Void_EventBase_IPanel_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060019DB RID: 6619 RVA: 0x0007AE54 File Offset: 0x00079054
		// Note: this type is marked as 'beforefieldinit'.
		static EventDispatchUtilities()
		{
			Il2CppClassPointerStore<EventDispatchUtilities>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "EventDispatchUtilities");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EventDispatchUtilities>.NativeClassPtr);
			EventDispatchUtilities.NativeMethodInfoPtr_PropagateEvent_Public_Static_Void_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDispatchUtilities>.NativeClassPtr, 100666262);
			EventDispatchUtilities.NativeMethodInfoPtr_PropagateToIMGUIContainer_Internal_Static_Void_VisualElement_EventBase_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDispatchUtilities>.NativeClassPtr, 100666263);
			EventDispatchUtilities.NativeMethodInfoPtr_ExecuteDefaultAction_Public_Static_Void_EventBase_IPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EventDispatchUtilities>.NativeClassPtr, 100666264);
		}

		// Token: 0x060019DC RID: 6620 RVA: 0x000022B4 File Offset: 0x000004B4
		public EventDispatchUtilities(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040011CA RID: 4554
		private static readonly IntPtr NativeMethodInfoPtr_PropagateEvent_Public_Static_Void_EventBase_0;

		// Token: 0x040011CB RID: 4555
		private static readonly IntPtr NativeMethodInfoPtr_PropagateToIMGUIContainer_Internal_Static_Void_VisualElement_EventBase_0;

		// Token: 0x040011CC RID: 4556
		private static readonly IntPtr NativeMethodInfoPtr_ExecuteDefaultAction_Public_Static_Void_EventBase_IPanel_0;
	}
}
