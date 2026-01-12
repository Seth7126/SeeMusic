using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.UIElements
{
	// Token: 0x02000063 RID: 99
	public class PointerDispatchState : Object
	{
		// Token: 0x060004CA RID: 1226 RVA: 0x00017DE0 File Offset: 0x00015FE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624678, XrefRangeEnd = 624699, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PointerDispatchState()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PointerDispatchState>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDispatchState.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x00017E2C File Offset: 0x0001602C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624699, XrefRangeEnd = 624702, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Reset()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDispatchState.NativeMethodInfoPtr_Reset_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00017E70 File Offset: 0x00016070
		[CallerCount(124)]
		[CachedScanResults(RefRangeStart = 523451, RefRangeEnd = 523575, XrefRangeStart = 523451, XrefRangeEnd = 523575, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IEventHandler GetCapturingElement(int pointerId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDispatchState.NativeMethodInfoPtr_GetCapturingElement_Public_IEventHandler_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IEventHandler>(intPtr3) : null;
			}
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x00017ED8 File Offset: 0x000160D8
		[CallerCount(0)]
		public unsafe bool HasPointerCapture(IEventHandler handler, int pointerId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointerId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDispatchState.NativeMethodInfoPtr_HasPointerCapture_Public_Boolean_IEventHandler_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060004CE RID: 1230 RVA: 0x00017F54 File Offset: 0x00016154
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624702, XrefRangeEnd = 624713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CapturePointer(IEventHandler handler, int pointerId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointerId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDispatchState.NativeMethodInfoPtr_CapturePointer_Public_Void_IEventHandler_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004CF RID: 1231 RVA: 0x00017FC0 File Offset: 0x000161C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624713, XrefRangeEnd = 624716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleasePointer(int pointerId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDispatchState.NativeMethodInfoPtr_ReleasePointer_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004D0 RID: 1232 RVA: 0x00018014 File Offset: 0x00016214
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624716, XrefRangeEnd = 624717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ReleasePointer(IEventHandler handler, int pointerId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(handler);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref pointerId;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDispatchState.NativeMethodInfoPtr_ReleasePointer_Public_Void_IEventHandler_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004D1 RID: 1233 RVA: 0x00018080 File Offset: 0x00016280
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 624768, RefRangeEnd = 624774, XrefRangeStart = 624717, XrefRangeEnd = 624768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ProcessPointerCapture(int pointerId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDispatchState.NativeMethodInfoPtr_ProcessPointerCapture_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004D2 RID: 1234 RVA: 0x000180D4 File Offset: 0x000162D4
		[CallerCount(0)]
		public unsafe void ActivateCompatibilityMouseEvents(int pointerId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDispatchState.NativeMethodInfoPtr_ActivateCompatibilityMouseEvents_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004D3 RID: 1235 RVA: 0x00018128 File Offset: 0x00016328
		[CallerCount(0)]
		public unsafe void PreventCompatibilityMouseEvents(int pointerId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref pointerId;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDispatchState.NativeMethodInfoPtr_PreventCompatibilityMouseEvents_Public_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060004D4 RID: 1236 RVA: 0x0001817C File Offset: 0x0001637C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 624774, XrefRangeEnd = 624777, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool ShouldSendCompatibilityMouseEvents(IPointerEvent evt)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(evt);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerDispatchState.NativeMethodInfoPtr_ShouldSendCompatibilityMouseEvents_Public_Boolean_IPointerEvent_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004D5 RID: 1237 RVA: 0x000181E4 File Offset: 0x000163E4
		// Note: this type is marked as 'beforefieldinit'.
		static PointerDispatchState()
		{
			Il2CppClassPointerStore<PointerDispatchState>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "PointerDispatchState");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PointerDispatchState>.NativeClassPtr);
			PointerDispatchState.NativeFieldInfoPtr_m_PendingPointerCapture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerDispatchState>.NativeClassPtr, "m_PendingPointerCapture");
			PointerDispatchState.NativeFieldInfoPtr_m_PointerCapture = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerDispatchState>.NativeClassPtr, "m_PointerCapture");
			PointerDispatchState.NativeFieldInfoPtr_m_ShouldSendCompatibilityMouseEvents = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<PointerDispatchState>.NativeClassPtr, "m_ShouldSendCompatibilityMouseEvents");
			PointerDispatchState.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDispatchState>.NativeClassPtr, 100663843);
			PointerDispatchState.NativeMethodInfoPtr_Reset_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDispatchState>.NativeClassPtr, 100663844);
			PointerDispatchState.NativeMethodInfoPtr_GetCapturingElement_Public_IEventHandler_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDispatchState>.NativeClassPtr, 100663845);
			PointerDispatchState.NativeMethodInfoPtr_HasPointerCapture_Public_Boolean_IEventHandler_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDispatchState>.NativeClassPtr, 100663846);
			PointerDispatchState.NativeMethodInfoPtr_CapturePointer_Public_Void_IEventHandler_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDispatchState>.NativeClassPtr, 100663847);
			PointerDispatchState.NativeMethodInfoPtr_ReleasePointer_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDispatchState>.NativeClassPtr, 100663848);
			PointerDispatchState.NativeMethodInfoPtr_ReleasePointer_Public_Void_IEventHandler_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDispatchState>.NativeClassPtr, 100663849);
			PointerDispatchState.NativeMethodInfoPtr_ProcessPointerCapture_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDispatchState>.NativeClassPtr, 100663850);
			PointerDispatchState.NativeMethodInfoPtr_ActivateCompatibilityMouseEvents_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDispatchState>.NativeClassPtr, 100663851);
			PointerDispatchState.NativeMethodInfoPtr_PreventCompatibilityMouseEvents_Public_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDispatchState>.NativeClassPtr, 100663852);
			PointerDispatchState.NativeMethodInfoPtr_ShouldSendCompatibilityMouseEvents_Public_Boolean_IPointerEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerDispatchState>.NativeClassPtr, 100663853);
		}

		// Token: 0x060004D6 RID: 1238 RVA: 0x000022B4 File Offset: 0x000004B4
		public PointerDispatchState(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x0001832C File Offset: 0x0001652C
		// (set) Token: 0x060004D8 RID: 1240 RVA: 0x00018360 File Offset: 0x00016560
		public unsafe Il2CppReferenceArray<IEventHandler> m_PendingPointerCapture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerDispatchState.NativeFieldInfoPtr_m_PendingPointerCapture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IEventHandler>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerDispatchState.NativeFieldInfoPtr_m_PendingPointerCapture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x060004D9 RID: 1241 RVA: 0x00018388 File Offset: 0x00016588
		// (set) Token: 0x060004DA RID: 1242 RVA: 0x000183BC File Offset: 0x000165BC
		public unsafe Il2CppReferenceArray<IEventHandler> m_PointerCapture
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerDispatchState.NativeFieldInfoPtr_m_PointerCapture);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<IEventHandler>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerDispatchState.NativeFieldInfoPtr_m_PointerCapture), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x060004DB RID: 1243 RVA: 0x000183E4 File Offset: 0x000165E4
		// (set) Token: 0x060004DC RID: 1244 RVA: 0x00018418 File Offset: 0x00016618
		public unsafe Il2CppStructArray<bool> m_ShouldSendCompatibilityMouseEvents
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerDispatchState.NativeFieldInfoPtr_m_ShouldSendCompatibilityMouseEvents);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(PointerDispatchState.NativeFieldInfoPtr_m_ShouldSendCompatibilityMouseEvents), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000360 RID: 864
		private static readonly IntPtr NativeFieldInfoPtr_m_PendingPointerCapture;

		// Token: 0x04000361 RID: 865
		private static readonly IntPtr NativeFieldInfoPtr_m_PointerCapture;

		// Token: 0x04000362 RID: 866
		private static readonly IntPtr NativeFieldInfoPtr_m_ShouldSendCompatibilityMouseEvents;

		// Token: 0x04000363 RID: 867
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000364 RID: 868
		private static readonly IntPtr NativeMethodInfoPtr_Reset_Internal_Void_0;

		// Token: 0x04000365 RID: 869
		private static readonly IntPtr NativeMethodInfoPtr_GetCapturingElement_Public_IEventHandler_Int32_0;

		// Token: 0x04000366 RID: 870
		private static readonly IntPtr NativeMethodInfoPtr_HasPointerCapture_Public_Boolean_IEventHandler_Int32_0;

		// Token: 0x04000367 RID: 871
		private static readonly IntPtr NativeMethodInfoPtr_CapturePointer_Public_Void_IEventHandler_Int32_0;

		// Token: 0x04000368 RID: 872
		private static readonly IntPtr NativeMethodInfoPtr_ReleasePointer_Public_Void_Int32_0;

		// Token: 0x04000369 RID: 873
		private static readonly IntPtr NativeMethodInfoPtr_ReleasePointer_Public_Void_IEventHandler_Int32_0;

		// Token: 0x0400036A RID: 874
		private static readonly IntPtr NativeMethodInfoPtr_ProcessPointerCapture_Public_Void_Int32_0;

		// Token: 0x0400036B RID: 875
		private static readonly IntPtr NativeMethodInfoPtr_ActivateCompatibilityMouseEvents_Public_Void_Int32_0;

		// Token: 0x0400036C RID: 876
		private static readonly IntPtr NativeMethodInfoPtr_PreventCompatibilityMouseEvents_Public_Void_Int32_0;

		// Token: 0x0400036D RID: 877
		private static readonly IntPtr NativeMethodInfoPtr_ShouldSendCompatibilityMouseEvents_Public_Boolean_IPointerEvent_0;
	}
}
