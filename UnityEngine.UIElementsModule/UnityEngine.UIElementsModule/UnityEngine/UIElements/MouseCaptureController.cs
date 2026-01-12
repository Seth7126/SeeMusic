using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x0200004D RID: 77
	public static class MouseCaptureController : Object
	{
		// Token: 0x06000330 RID: 816 RVA: 0x000105E8 File Offset: 0x0000E7E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 623613, XrefRangeEnd = 623628, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasMouseCapture(this IEventHandler handler)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseCaptureController.NativeMethodInfoPtr_HasMouseCapture_Public_Static_Boolean_IEventHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00010640 File Offset: 0x0000E840
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 623661, RefRangeEnd = 623663, XrefRangeStart = 623628, XrefRangeEnd = 623661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CaptureMouse(this IEventHandler handler)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseCaptureController.NativeMethodInfoPtr_CaptureMouse_Public_Static_Void_IEventHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000332 RID: 818 RVA: 0x0001068C File Offset: 0x0000E88C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 623683, RefRangeEnd = 623687, XrefRangeStart = 623663, XrefRangeEnd = 623683, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReleaseMouse(this IEventHandler handler)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseCaptureController.NativeMethodInfoPtr_ReleaseMouse_Public_Static_Void_IEventHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000333 RID: 819 RVA: 0x000106D8 File Offset: 0x0000E8D8
		// Note: this type is marked as 'beforefieldinit'.
		static MouseCaptureController()
		{
			Il2CppClassPointerStore<MouseCaptureController>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "MouseCaptureController");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MouseCaptureController>.NativeClassPtr);
			MouseCaptureController.NativeMethodInfoPtr_HasMouseCapture_Public_Static_Boolean_IEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseCaptureController>.NativeClassPtr, 100663646);
			MouseCaptureController.NativeMethodInfoPtr_CaptureMouse_Public_Static_Void_IEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseCaptureController>.NativeClassPtr, 100663647);
			MouseCaptureController.NativeMethodInfoPtr_ReleaseMouse_Public_Static_Void_IEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseCaptureController>.NativeClassPtr, 100663648);
		}

		// Token: 0x06000334 RID: 820 RVA: 0x000022B4 File Offset: 0x000004B4
		public MouseCaptureController(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000335 RID: 821 RVA: 0x00003789 File Offset: 0x00001989
		public static bool IsMouseCaptured()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000336 RID: 822 RVA: 0x00003789 File Offset: 0x00001989
		public static void ReleaseMouse()
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0400022E RID: 558
		private static readonly IntPtr NativeMethodInfoPtr_HasMouseCapture_Public_Static_Boolean_IEventHandler_0;

		// Token: 0x0400022F RID: 559
		private static readonly IntPtr NativeMethodInfoPtr_CaptureMouse_Public_Static_Void_IEventHandler_0;

		// Token: 0x04000230 RID: 560
		private static readonly IntPtr NativeMethodInfoPtr_ReleaseMouse_Public_Static_Void_IEventHandler_0;
	}
}
