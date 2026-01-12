using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020001FB RID: 507
	public class MouseUpEvent : MouseEventBase<MouseUpEvent>
	{
		// Token: 0x06001A93 RID: 6803 RVA: 0x0007E94C File Offset: 0x0007CB4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 650710, XrefRangeEnd = 650713, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MouseUpEvent.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A94 RID: 6804 RVA: 0x0007E99C File Offset: 0x0007CB9C
		[CallerCount(0)]
		public new unsafe void LocalInit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseUpEvent.NativeMethodInfoPtr_LocalInit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A95 RID: 6805 RVA: 0x0007E9E0 File Offset: 0x0007CBE0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 650713, XrefRangeEnd = 650716, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MouseUpEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MouseUpEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseUpEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A96 RID: 6806 RVA: 0x0007EA2C File Offset: 0x0007CC2C
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 650742, RefRangeEnd = 650746, XrefRangeStart = 650716, XrefRangeEnd = 650742, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MouseUpEvent MakeFromPointerEvent(IPointerEvent pointerEvent)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pointerEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseUpEvent.NativeMethodInfoPtr_MakeFromPointerEvent_Private_Static_MouseUpEvent_IPointerEvent_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MouseUpEvent>(intPtr3) : null;
			}
		}

		// Token: 0x06001A97 RID: 6807 RVA: 0x0007EA8C File Offset: 0x0007CC8C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 650747, RefRangeEnd = 650749, XrefRangeStart = 650746, XrefRangeEnd = 650747, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MouseUpEvent GetPooled(PointerUpEvent pointerEvent)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pointerEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseUpEvent.NativeMethodInfoPtr_GetPooled_Internal_Static_MouseUpEvent_PointerUpEvent_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MouseUpEvent>(intPtr3) : null;
			}
		}

		// Token: 0x06001A98 RID: 6808 RVA: 0x0007EAEC File Offset: 0x0007CCEC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 650747, RefRangeEnd = 650749, XrefRangeStart = 650747, XrefRangeEnd = 650749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MouseUpEvent GetPooled(PointerMoveEvent pointerEvent)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pointerEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseUpEvent.NativeMethodInfoPtr_GetPooled_Internal_Static_MouseUpEvent_PointerMoveEvent_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MouseUpEvent>(intPtr3) : null;
			}
		}

		// Token: 0x06001A99 RID: 6809 RVA: 0x0007EB4C File Offset: 0x0007CD4C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 650747, RefRangeEnd = 650749, XrefRangeStart = 650747, XrefRangeEnd = 650749, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MouseUpEvent GetPooled(PointerCancelEvent pointerEvent)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pointerEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseUpEvent.NativeMethodInfoPtr_GetPooled_Internal_Static_MouseUpEvent_PointerCancelEvent_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MouseUpEvent>(intPtr3) : null;
			}
		}

		// Token: 0x06001A9A RID: 6810 RVA: 0x0007EBAC File Offset: 0x0007CDAC
		// Note: this type is marked as 'beforefieldinit'.
		static MouseUpEvent()
		{
			Il2CppClassPointerStore<MouseUpEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "MouseUpEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MouseUpEvent>.NativeClassPtr);
			MouseUpEvent.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseUpEvent>.NativeClassPtr, 100666379);
			MouseUpEvent.NativeMethodInfoPtr_LocalInit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseUpEvent>.NativeClassPtr, 100666380);
			MouseUpEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseUpEvent>.NativeClassPtr, 100666381);
			MouseUpEvent.NativeMethodInfoPtr_MakeFromPointerEvent_Private_Static_MouseUpEvent_IPointerEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseUpEvent>.NativeClassPtr, 100666382);
			MouseUpEvent.NativeMethodInfoPtr_GetPooled_Internal_Static_MouseUpEvent_PointerUpEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseUpEvent>.NativeClassPtr, 100666383);
			MouseUpEvent.NativeMethodInfoPtr_GetPooled_Internal_Static_MouseUpEvent_PointerMoveEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseUpEvent>.NativeClassPtr, 100666384);
			MouseUpEvent.NativeMethodInfoPtr_GetPooled_Internal_Static_MouseUpEvent_PointerCancelEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseUpEvent>.NativeClassPtr, 100666385);
		}

		// Token: 0x06001A9B RID: 6811 RVA: 0x0007EC68 File Offset: 0x0007CE68
		public MouseUpEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001A9C RID: 6812 RVA: 0x00003789 File Offset: 0x00001989
		public new static MouseUpEvent GetPooled(Event systemEvent)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x04001255 RID: 4693
		private static readonly IntPtr NativeMethodInfoPtr_Init_Protected_Virtual_Void_0;

		// Token: 0x04001256 RID: 4694
		private static readonly IntPtr NativeMethodInfoPtr_LocalInit_Private_Void_0;

		// Token: 0x04001257 RID: 4695
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001258 RID: 4696
		private static readonly IntPtr NativeMethodInfoPtr_MakeFromPointerEvent_Private_Static_MouseUpEvent_IPointerEvent_0;

		// Token: 0x04001259 RID: 4697
		private static readonly IntPtr NativeMethodInfoPtr_GetPooled_Internal_Static_MouseUpEvent_PointerUpEvent_0;

		// Token: 0x0400125A RID: 4698
		private static readonly IntPtr NativeMethodInfoPtr_GetPooled_Internal_Static_MouseUpEvent_PointerMoveEvent_0;

		// Token: 0x0400125B RID: 4699
		private static readonly IntPtr NativeMethodInfoPtr_GetPooled_Internal_Static_MouseUpEvent_PointerCancelEvent_0;
	}
}
