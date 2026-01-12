using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine.Events;

namespace Crosstales.FB
{
	// Token: 0x0200005E RID: 94
	[Serializable]
	public class OnSaveFileCompleted : UnityEvent<bool, string>
	{
		// Token: 0x0600056E RID: 1390 RVA: 0x0001A97C File Offset: 0x00018B7C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034793, XrefRangeEnd = 1034796, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OnSaveFileCompleted()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OnSaveFileCompleted>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OnSaveFileCompleted.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x0001A9C7 File Offset: 0x00018BC7
		// Note: this type is marked as 'beforefieldinit'.
		static OnSaveFileCompleted()
		{
			Il2CppClassPointerStore<OnSaveFileCompleted>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.FB", "OnSaveFileCompleted");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OnSaveFileCompleted>.NativeClassPtr);
			OnSaveFileCompleted.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OnSaveFileCompleted>.NativeClassPtr, 100663892);
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x0001AA00 File Offset: 0x00018C00
		public OnSaveFileCompleted(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040003E2 RID: 994
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
