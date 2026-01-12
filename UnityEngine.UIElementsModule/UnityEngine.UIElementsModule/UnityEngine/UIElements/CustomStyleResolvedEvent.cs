using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace UnityEngine.UIElements
{
	// Token: 0x0200022C RID: 556
	public class CustomStyleResolvedEvent : EventBase<CustomStyleResolvedEvent>
	{
		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x06001C46 RID: 7238 RVA: 0x0008673C File Offset: 0x0008493C
		public unsafe ICustomStyle customStyle
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 652152, RefRangeEnd = 652160, XrefRangeStart = 652148, XrefRangeEnd = 652152, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomStyleResolvedEvent.NativeMethodInfoPtr_get_customStyle_Public_get_ICustomStyle_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ICustomStyle>(intPtr3) : null;
			}
		}

		// Token: 0x06001C47 RID: 7239 RVA: 0x00086794 File Offset: 0x00084994
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 652160, XrefRangeEnd = 652166, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CustomStyleResolvedEvent()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CustomStyleResolvedEvent>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomStyleResolvedEvent.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001C48 RID: 7240 RVA: 0x000867E0 File Offset: 0x000849E0
		// Note: this type is marked as 'beforefieldinit'.
		static CustomStyleResolvedEvent()
		{
			Il2CppClassPointerStore<CustomStyleResolvedEvent>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UIElementsModule.dll", "UnityEngine.UIElements", "CustomStyleResolvedEvent");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CustomStyleResolvedEvent>.NativeClassPtr);
			CustomStyleResolvedEvent.NativeMethodInfoPtr_get_customStyle_Public_get_ICustomStyle_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomStyleResolvedEvent>.NativeClassPtr, 100666613);
			CustomStyleResolvedEvent.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomStyleResolvedEvent>.NativeClassPtr, 100666614);
		}

		// Token: 0x06001C49 RID: 7241 RVA: 0x00086838 File Offset: 0x00084A38
		public CustomStyleResolvedEvent(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001384 RID: 4996
		private static readonly IntPtr NativeMethodInfoPtr_get_customStyle_Public_get_ICustomStyle_0;

		// Token: 0x04001385 RID: 4997
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
