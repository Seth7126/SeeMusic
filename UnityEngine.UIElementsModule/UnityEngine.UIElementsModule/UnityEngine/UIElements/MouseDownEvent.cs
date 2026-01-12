using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x020001FA RID: 506
	public class MouseDownEvent : MouseEventBase<MouseDownEvent>
	{
		// Token: 0x06001A8A RID: 6794 RVA: 0x0007E698 File Offset: 0x0007C898
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 650673, XrefRangeEnd = 650676, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MouseDownEvent.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A8B RID: 6795 RVA: 0x0007E6E8 File Offset: 0x0007C8E8
		[CallerCount(0)]
		public new unsafe void LocalInit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseDownEvent.NativeMethodInfoPtr_LocalInit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A8C RID: 6796 RVA: 0x0007E72C File Offset: 0x0007C92C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 650676, XrefRangeEnd = 650679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MouseDownEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MouseDownEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseDownEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001A8D RID: 6797 RVA: 0x0007E778 File Offset: 0x0007C978
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 650705, RefRangeEnd = 650709, XrefRangeStart = 650679, XrefRangeEnd = 650705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MouseDownEvent MakeFromPointerEvent(IPointerEvent pointerEvent)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pointerEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseDownEvent.NativeMethodInfoPtr_MakeFromPointerEvent_Private_Static_MouseDownEvent_IPointerEvent_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MouseDownEvent>(intPtr3) : null;
			}
		}

		// Token: 0x06001A8E RID: 6798 RVA: 0x0007E7D8 File Offset: 0x0007C9D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 650709, XrefRangeEnd = 650710, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MouseDownEvent GetPooled(PointerDownEvent pointerEvent)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pointerEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseDownEvent.NativeMethodInfoPtr_GetPooled_Internal_Static_MouseDownEvent_PointerDownEvent_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MouseDownEvent>(intPtr3) : null;
			}
		}

		// Token: 0x06001A8F RID: 6799 RVA: 0x0007E838 File Offset: 0x0007CA38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 0, XrefRangeEnd = 0, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static MouseDownEvent GetPooled(PointerMoveEvent pointerEvent)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(pointerEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseDownEvent.NativeMethodInfoPtr_GetPooled_Internal_Static_MouseDownEvent_PointerMoveEvent_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MouseDownEvent>(intPtr3) : null;
			}
		}

		// Token: 0x06001A90 RID: 6800 RVA: 0x0007E898 File Offset: 0x0007CA98
		// Note: this type is marked as 'beforefieldinit'.
		static MouseDownEvent()
		{
			Il2CppClassPointerStore<MouseDownEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "MouseDownEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MouseDownEvent>.NativeClassPtr);
			MouseDownEvent.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseDownEvent>.NativeClassPtr, 100666373);
			MouseDownEvent.NativeMethodInfoPtr_LocalInit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseDownEvent>.NativeClassPtr, 100666374);
			MouseDownEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseDownEvent>.NativeClassPtr, 100666375);
			MouseDownEvent.NativeMethodInfoPtr_MakeFromPointerEvent_Private_Static_MouseDownEvent_IPointerEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseDownEvent>.NativeClassPtr, 100666376);
			MouseDownEvent.NativeMethodInfoPtr_GetPooled_Internal_Static_MouseDownEvent_PointerDownEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseDownEvent>.NativeClassPtr, 100666377);
			MouseDownEvent.NativeMethodInfoPtr_GetPooled_Internal_Static_MouseDownEvent_PointerMoveEvent_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseDownEvent>.NativeClassPtr, 100666378);
		}

		// Token: 0x06001A91 RID: 6801 RVA: 0x0007E940 File Offset: 0x0007CB40
		public MouseDownEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001A92 RID: 6802 RVA: 0x00003789 File Offset: 0x00001989
		public new static MouseDownEvent GetPooled(Event systemEvent)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0400124F RID: 4687
		private static readonly IntPtr NativeMethodInfoPtr_Init_Protected_Virtual_Void_0;

		// Token: 0x04001250 RID: 4688
		private static readonly IntPtr NativeMethodInfoPtr_LocalInit_Private_Void_0;

		// Token: 0x04001251 RID: 4689
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001252 RID: 4690
		private static readonly IntPtr NativeMethodInfoPtr_MakeFromPointerEvent_Private_Static_MouseDownEvent_IPointerEvent_0;

		// Token: 0x04001253 RID: 4691
		private static readonly IntPtr NativeMethodInfoPtr_GetPooled_Internal_Static_MouseDownEvent_PointerDownEvent_0;

		// Token: 0x04001254 RID: 4692
		private static readonly IntPtr NativeMethodInfoPtr_GetPooled_Internal_Static_MouseDownEvent_PointerMoveEvent_0;
	}
}
