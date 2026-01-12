using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000202 RID: 514
	public class MouseLeaveWindowEvent : MouseEventBase<MouseLeaveWindowEvent>
	{
		// Token: 0x06001AC3 RID: 6851 RVA: 0x0007F6D0 File Offset: 0x0007D8D0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 650819, XrefRangeEnd = 650825, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MouseLeaveWindowEvent.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AC4 RID: 6852 RVA: 0x0007F720 File Offset: 0x0007D920
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 650825, XrefRangeEnd = 650828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe void LocalInit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseLeaveWindowEvent.NativeMethodInfoPtr_LocalInit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AC5 RID: 6853 RVA: 0x0007F764 File Offset: 0x0007D964
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 650828, XrefRangeEnd = 650834, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MouseLeaveWindowEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MouseLeaveWindowEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseLeaveWindowEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001AC6 RID: 6854 RVA: 0x0007F7B0 File Offset: 0x0007D9B0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 650850, RefRangeEnd = 650851, XrefRangeStart = 650834, XrefRangeEnd = 650850, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public new unsafe static MouseLeaveWindowEvent GetPooled(Event systemEvent)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(systemEvent);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MouseLeaveWindowEvent.NativeMethodInfoPtr_GetPooled_Public_Static_MouseLeaveWindowEvent_Event_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MouseLeaveWindowEvent>(intPtr3) : null;
			}
		}

		// Token: 0x06001AC7 RID: 6855 RVA: 0x0007F810 File Offset: 0x0007DA10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 650851, XrefRangeEnd = 650862, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void PostDispatch(IPanel panel)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(panel);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), MouseLeaveWindowEvent.NativeMethodInfoPtr_PostDispatch_FamOrAssem_Virtual_Void_IPanel_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001AC8 RID: 6856 RVA: 0x0007F874 File Offset: 0x0007DA74
		// Note: this type is marked as 'beforefieldinit'.
		static MouseLeaveWindowEvent()
		{
			Il2CppClassPointerStore<MouseLeaveWindowEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "MouseLeaveWindowEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MouseLeaveWindowEvent>.NativeClassPtr);
			MouseLeaveWindowEvent.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseLeaveWindowEvent>.NativeClassPtr, 100666408);
			MouseLeaveWindowEvent.NativeMethodInfoPtr_LocalInit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseLeaveWindowEvent>.NativeClassPtr, 100666409);
			MouseLeaveWindowEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseLeaveWindowEvent>.NativeClassPtr, 100666410);
			MouseLeaveWindowEvent.NativeMethodInfoPtr_GetPooled_Public_Static_MouseLeaveWindowEvent_Event_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseLeaveWindowEvent>.NativeClassPtr, 100666411);
			MouseLeaveWindowEvent.NativeMethodInfoPtr_PostDispatch_FamOrAssem_Virtual_Void_IPanel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MouseLeaveWindowEvent>.NativeClassPtr, 100666412);
		}

		// Token: 0x06001AC9 RID: 6857 RVA: 0x0007F908 File Offset: 0x0007DB08
		public MouseLeaveWindowEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001273 RID: 4723
		private static readonly IntPtr NativeMethodInfoPtr_Init_Protected_Virtual_Void_0;

		// Token: 0x04001274 RID: 4724
		private static readonly IntPtr NativeMethodInfoPtr_LocalInit_Private_Void_0;

		// Token: 0x04001275 RID: 4725
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04001276 RID: 4726
		private static readonly IntPtr NativeMethodInfoPtr_GetPooled_Public_Static_MouseLeaveWindowEvent_Event_0;

		// Token: 0x04001277 RID: 4727
		private static readonly IntPtr NativeMethodInfoPtr_PostDispatch_FamOrAssem_Virtual_Void_IPanel_0;
	}
}
