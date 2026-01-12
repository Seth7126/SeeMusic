using System;
using Crosstales.Common.Util;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Crosstales.FB.Util
{
	// Token: 0x02000075 RID: 117
	public class Helper : BaseHelper
	{
		// Token: 0x06000758 RID: 1880 RVA: 0x000244DC File Offset: 0x000226DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035907, XrefRangeEnd = 1035911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Helper()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Helper>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Helper.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x00024527 File Offset: 0x00022727
		// Note: this type is marked as 'beforefieldinit'.
		static Helper()
		{
			Il2CppClassPointerStore<Helper>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.FB.Util", "Helper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Helper>.NativeClassPtr);
			Helper.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Helper>.NativeClassPtr, 100664102);
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x00024560 File Offset: 0x00022760
		public Helper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400053B RID: 1339
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
