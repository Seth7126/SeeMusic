using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000062 RID: 98
	public static class PointerCaptureHelper : Object
	{
		// Token: 0x060004BD RID: 1213 RVA: 0x000178D8 File Offset: 0x00015AD8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624577, XrefRangeEnd = 624583, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static PointerDispatchState GetStateFor(IEventHandler handler)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerCaptureHelper.NativeMethodInfoPtr_GetStateFor_Private_Static_PointerDispatchState_IEventHandler_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<PointerDispatchState>(intPtr3) : null;
			}
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00017938 File Offset: 0x00015B38
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 624589, RefRangeEnd = 624592, XrefRangeStart = 624583, XrefRangeEnd = 624589, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasPointerCapture(this IEventHandler handler, int pointerId)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointerId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerCaptureHelper.NativeMethodInfoPtr_HasPointerCapture_Public_Static_Boolean_IEventHandler_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004BF RID: 1215 RVA: 0x000179A4 File Offset: 0x00015BA4
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 624609, RefRangeEnd = 624613, XrefRangeStart = 624592, XrefRangeEnd = 624609, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CapturePointer(this IEventHandler handler, int pointerId)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointerId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerCaptureHelper.NativeMethodInfoPtr_CapturePointer_Public_Static_Void_IEventHandler_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004C0 RID: 1216 RVA: 0x00017A04 File Offset: 0x00015C04
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 624620, RefRangeEnd = 624626, XrefRangeStart = 624613, XrefRangeEnd = 624620, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReleasePointer(this IEventHandler handler, int pointerId)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointerId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerCaptureHelper.NativeMethodInfoPtr_ReleasePointer_Public_Static_Void_IEventHandler_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004C1 RID: 1217 RVA: 0x00017A64 File Offset: 0x00015C64
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 624629, RefRangeEnd = 624633, XrefRangeStart = 624626, XrefRangeEnd = 624629, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IEventHandler GetCapturingElement(this IPanel panel, int pointerId)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(panel);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointerId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerCaptureHelper.NativeMethodInfoPtr_GetCapturingElement_Public_Static_IEventHandler_IPanel_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEventHandler>(intPtr3) : null;
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00017AD8 File Offset: 0x00015CD8
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 624637, RefRangeEnd = 624640, XrefRangeStart = 624633, XrefRangeEnd = 624637, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ReleasePointer(this IPanel panel, int pointerId)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(panel);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointerId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerCaptureHelper.NativeMethodInfoPtr_ReleasePointer_Public_Static_Void_IPanel_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x00017B38 File Offset: 0x00015D38
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 624643, RefRangeEnd = 624645, XrefRangeStart = 624640, XrefRangeEnd = 624643, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ActivateCompatibilityMouseEvents(this IPanel panel, int pointerId)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(panel);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointerId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerCaptureHelper.NativeMethodInfoPtr_ActivateCompatibilityMouseEvents_Internal_Static_Void_IPanel_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x00017B98 File Offset: 0x00015D98
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 624648, RefRangeEnd = 624654, XrefRangeStart = 624645, XrefRangeEnd = 624648, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PreventCompatibilityMouseEvents(this IPanel panel, int pointerId)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(panel);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointerId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerCaptureHelper.NativeMethodInfoPtr_PreventCompatibilityMouseEvents_Internal_Static_Void_IPanel_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x00017BF8 File Offset: 0x00015DF8
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 624668, RefRangeEnd = 624673, XrefRangeStart = 624654, XrefRangeEnd = 624668, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool ShouldSendCompatibilityMouseEvents(this IPanel panel, IPointerEvent evt)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(panel);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(evt);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerCaptureHelper.NativeMethodInfoPtr_ShouldSendCompatibilityMouseEvents_Internal_Static_Boolean_IPanel_IPointerEvent_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x00017C68 File Offset: 0x00015E68
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 624677, RefRangeEnd = 624678, XrefRangeStart = 624673, XrefRangeEnd = 624677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ProcessPointerCapture(this IPanel panel, int pointerId)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(panel);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointerId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerCaptureHelper.NativeMethodInfoPtr_ProcessPointerCapture_Internal_Static_Void_IPanel_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004C7 RID: 1223 RVA: 0x00017CC8 File Offset: 0x00015EC8
		// Note: this type is marked as 'beforefieldinit'.
		static PointerCaptureHelper()
		{
			Il2CppClassPointerStore<PointerCaptureHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "PointerCaptureHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PointerCaptureHelper>.NativeClassPtr);
			PointerCaptureHelper.NativeMethodInfoPtr_GetStateFor_Private_Static_PointerDispatchState_IEventHandler_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerCaptureHelper>.NativeClassPtr, 100663833);
			PointerCaptureHelper.NativeMethodInfoPtr_HasPointerCapture_Public_Static_Boolean_IEventHandler_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerCaptureHelper>.NativeClassPtr, 100663834);
			PointerCaptureHelper.NativeMethodInfoPtr_CapturePointer_Public_Static_Void_IEventHandler_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerCaptureHelper>.NativeClassPtr, 100663835);
			PointerCaptureHelper.NativeMethodInfoPtr_ReleasePointer_Public_Static_Void_IEventHandler_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerCaptureHelper>.NativeClassPtr, 100663836);
			PointerCaptureHelper.NativeMethodInfoPtr_GetCapturingElement_Public_Static_IEventHandler_IPanel_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerCaptureHelper>.NativeClassPtr, 100663837);
			PointerCaptureHelper.NativeMethodInfoPtr_ReleasePointer_Public_Static_Void_IPanel_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerCaptureHelper>.NativeClassPtr, 100663838);
			PointerCaptureHelper.NativeMethodInfoPtr_ActivateCompatibilityMouseEvents_Internal_Static_Void_IPanel_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerCaptureHelper>.NativeClassPtr, 100663839);
			PointerCaptureHelper.NativeMethodInfoPtr_PreventCompatibilityMouseEvents_Internal_Static_Void_IPanel_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerCaptureHelper>.NativeClassPtr, 100663840);
			PointerCaptureHelper.NativeMethodInfoPtr_ShouldSendCompatibilityMouseEvents_Internal_Static_Boolean_IPanel_IPointerEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerCaptureHelper>.NativeClassPtr, 100663841);
			PointerCaptureHelper.NativeMethodInfoPtr_ProcessPointerCapture_Internal_Static_Void_IPanel_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerCaptureHelper>.NativeClassPtr, 100663842);
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x000022B4 File Offset: 0x000004B4
		public PointerCaptureHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x00017DC0 File Offset: 0x00015FC0
		public static void ResetPointerDispatchState(IPanel panel)
		{
			if (panel != null)
			{
				EventDispatcher dispatcher = panel.dispatcher;
				if (dispatcher != null)
				{
					dispatcher.pointerState.Reset();
				}
			}
		}

		// Token: 0x04000356 RID: 854
		private static readonly IntPtr NativeMethodInfoPtr_GetStateFor_Private_Static_PointerDispatchState_IEventHandler_0;

		// Token: 0x04000357 RID: 855
		private static readonly IntPtr NativeMethodInfoPtr_HasPointerCapture_Public_Static_Boolean_IEventHandler_Int32_0;

		// Token: 0x04000358 RID: 856
		private static readonly IntPtr NativeMethodInfoPtr_CapturePointer_Public_Static_Void_IEventHandler_Int32_0;

		// Token: 0x04000359 RID: 857
		private static readonly IntPtr NativeMethodInfoPtr_ReleasePointer_Public_Static_Void_IEventHandler_Int32_0;

		// Token: 0x0400035A RID: 858
		private static readonly IntPtr NativeMethodInfoPtr_GetCapturingElement_Public_Static_IEventHandler_IPanel_Int32_0;

		// Token: 0x0400035B RID: 859
		private static readonly IntPtr NativeMethodInfoPtr_ReleasePointer_Public_Static_Void_IPanel_Int32_0;

		// Token: 0x0400035C RID: 860
		private static readonly IntPtr NativeMethodInfoPtr_ActivateCompatibilityMouseEvents_Internal_Static_Void_IPanel_Int32_0;

		// Token: 0x0400035D RID: 861
		private static readonly IntPtr NativeMethodInfoPtr_PreventCompatibilityMouseEvents_Internal_Static_Void_IPanel_Int32_0;

		// Token: 0x0400035E RID: 862
		private static readonly IntPtr NativeMethodInfoPtr_ShouldSendCompatibilityMouseEvents_Internal_Static_Boolean_IPanel_IPointerEvent_0;

		// Token: 0x0400035F RID: 863
		private static readonly IntPtr NativeMethodInfoPtr_ProcessPointerCapture_Internal_Static_Void_IPanel_Int32_0;
	}
}
