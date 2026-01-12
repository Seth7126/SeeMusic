using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000235 RID: 565
	public class IMGUIEvent : EventBase<IMGUIEvent>
	{
		// Token: 0x06001C87 RID: 7303 RVA: 0x000876C0 File Offset: 0x000858C0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 652272, RefRangeEnd = 652273, XrefRangeStart = 652265, XrefRangeEnd = 652272, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IMGUIEvent GetPooled(Event systemEvent)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(systemEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIEvent.NativeMethodInfoPtr_GetPooled_Public_Static_IMGUIEvent_Event_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IMGUIEvent>(intPtr3) : null;
			}
		}

		// Token: 0x06001C88 RID: 7304 RVA: 0x00087720 File Offset: 0x00085920
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652273, XrefRangeEnd = 652276, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), IMGUIEvent.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C89 RID: 7305 RVA: 0x00087770 File Offset: 0x00085970
		[CallerCount(0)]
		public new unsafe void LocalInit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIEvent.NativeMethodInfoPtr_LocalInit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C8A RID: 7306 RVA: 0x000877B4 File Offset: 0x000859B4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652276, XrefRangeEnd = 652282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IMGUIEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IMGUIEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IMGUIEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C8B RID: 7307 RVA: 0x00087800 File Offset: 0x00085A00
		// Note: this type is marked as 'beforefieldinit'.
		static IMGUIEvent()
		{
			Il2CppClassPointerStore<IMGUIEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "IMGUIEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IMGUIEvent>.NativeClassPtr);
			IMGUIEvent.NativeMethodInfoPtr_GetPooled_Public_Static_IMGUIEvent_Event_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIEvent>.NativeClassPtr, 100666640);
			IMGUIEvent.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIEvent>.NativeClassPtr, 100666641);
			IMGUIEvent.NativeMethodInfoPtr_LocalInit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIEvent>.NativeClassPtr, 100666642);
			IMGUIEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IMGUIEvent>.NativeClassPtr, 100666643);
		}

		// Token: 0x06001C8C RID: 7308 RVA: 0x00087880 File Offset: 0x00085A80
		public IMGUIEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040013A5 RID: 5029
		private static readonly IntPtr NativeMethodInfoPtr_GetPooled_Public_Static_IMGUIEvent_Event_0;

		// Token: 0x040013A6 RID: 5030
		private static readonly IntPtr NativeMethodInfoPtr_Init_Protected_Virtual_Void_0;

		// Token: 0x040013A7 RID: 5031
		private static readonly IntPtr NativeMethodInfoPtr_LocalInit_Private_Void_0;

		// Token: 0x040013A8 RID: 5032
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
