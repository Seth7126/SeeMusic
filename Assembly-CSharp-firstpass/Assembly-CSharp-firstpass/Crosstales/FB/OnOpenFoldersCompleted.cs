using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine.Events;

namespace Crosstales.FB
{
	// Token: 0x0200005D RID: 93
	[Serializable]
	public class OnOpenFoldersCompleted : UnityEvent<bool, string, string>
	{
		// Token: 0x0600056B RID: 1387 RVA: 0x0001A8F8 File Offset: 0x00018AF8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1034790, XrefRangeEnd = 1034793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe OnOpenFoldersCompleted()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<OnOpenFoldersCompleted>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(OnOpenFoldersCompleted.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x0001A943 File Offset: 0x00018B43
		// Note: this type is marked as 'beforefieldinit'.
		static OnOpenFoldersCompleted()
		{
			Il2CppClassPointerStore<OnOpenFoldersCompleted>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.FB", "OnOpenFoldersCompleted");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<OnOpenFoldersCompleted>.NativeClassPtr);
			OnOpenFoldersCompleted.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<OnOpenFoldersCompleted>.NativeClassPtr, 100663891);
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0001A8EC File Offset: 0x00018AEC
		public OnOpenFoldersCompleted(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040003E1 RID: 993
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
