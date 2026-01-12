using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Crosstales.FB.Util
{
	// Token: 0x02000076 RID: 118
	public class SetupProject : Object
	{
		// Token: 0x0600075B RID: 1883 RVA: 0x0002456C File Offset: 0x0002276C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1035911, XrefRangeEnd = 1035942, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void setup()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SetupProject.NativeMethodInfoPtr_setup_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x000245A0 File Offset: 0x000227A0
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SetupProject()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SetupProject>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SetupProject.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x000245EC File Offset: 0x000227EC
		// Note: this type is marked as 'beforefieldinit'.
		static SetupProject()
		{
			Il2CppClassPointerStore<SetupProject>.NativeClassPtr = IL2CPP.GetIl2CppClass("Assembly-CSharp-firstpass.dll", "Crosstales.FB.Util", "SetupProject");
			SetupProject.NativeMethodInfoPtr_setup_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SetupProject>.NativeClassPtr, 100664104);
			SetupProject.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SetupProject>.NativeClassPtr, 100664105);
		}

		// Token: 0x0600075E RID: 1886 RVA: 0x000027A0 File Offset: 0x000009A0
		public SetupProject(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x0400053C RID: 1340
		private static readonly IntPtr NativeMethodInfoPtr_setup_Private_Static_Void_0;

		// Token: 0x0400053D RID: 1341
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
