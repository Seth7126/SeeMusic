using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x02000227 RID: 551
	public sealed class PointerLeaveEvent : PointerEventBase<PointerLeaveEvent>
	{
		// Token: 0x06001C29 RID: 7209 RVA: 0x000860A8 File Offset: 0x000842A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652057, XrefRangeEnd = 652060, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Init()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerLeaveEvent.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C2A RID: 7210 RVA: 0x000860EC File Offset: 0x000842EC
		[CallerCount(0)]
		public new unsafe void LocalInit()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerLeaveEvent.NativeMethodInfoPtr_LocalInit_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C2B RID: 7211 RVA: 0x00086130 File Offset: 0x00084330
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652060, XrefRangeEnd = 652063, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe PointerLeaveEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<PointerLeaveEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(PointerLeaveEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C2C RID: 7212 RVA: 0x0008617C File Offset: 0x0008437C
		// Note: this type is marked as 'beforefieldinit'.
		static PointerLeaveEvent()
		{
			Il2CppClassPointerStore<PointerLeaveEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "PointerLeaveEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<PointerLeaveEvent>.NativeClassPtr);
			PointerLeaveEvent.NativeMethodInfoPtr_Init_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerLeaveEvent>.NativeClassPtr, 100666603);
			PointerLeaveEvent.NativeMethodInfoPtr_LocalInit_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerLeaveEvent>.NativeClassPtr, 100666604);
			PointerLeaveEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<PointerLeaveEvent>.NativeClassPtr, 100666605);
		}

		// Token: 0x06001C2D RID: 7213 RVA: 0x000861E8 File Offset: 0x000843E8
		public PointerLeaveEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001371 RID: 4977
		private static readonly IntPtr NativeMethodInfoPtr_Init_Protected_Virtual_Void_0;

		// Token: 0x04001372 RID: 4978
		private static readonly IntPtr NativeMethodInfoPtr_LocalInit_Private_Void_0;

		// Token: 0x04001373 RID: 4979
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
