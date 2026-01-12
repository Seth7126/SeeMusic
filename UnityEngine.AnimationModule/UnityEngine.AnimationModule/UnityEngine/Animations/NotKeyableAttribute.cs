using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine.Animations
{
	// Token: 0x020000EE RID: 238
	public class NotKeyableAttribute : Attribute
	{
		// Token: 0x0600041C RID: 1052 RVA: 0x00008A2C File Offset: 0x00006C2C
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe NotKeyableAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<NotKeyableAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(NotKeyableAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600041D RID: 1053 RVA: 0x00008A77 File Offset: 0x00006C77
		// Note: this type is marked as 'beforefieldinit'.
		static NotKeyableAttribute()
		{
			Il2CppClassPointerStore<NotKeyableAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.AnimationModule.dll", "UnityEngine.Animations", "NotKeyableAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<NotKeyableAttribute>.NativeClassPtr);
			NotKeyableAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<NotKeyableAttribute>.NativeClassPtr, 100663359);
		}

		// Token: 0x0600041E RID: 1054 RVA: 0x00002075 File Offset: 0x00000275
		public NotKeyableAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400017E RID: 382
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
