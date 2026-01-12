using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace ForieroEngine.EnumUtilities
{
	// Token: 0x0200005B RID: 91
	public class EnumUtil : EnumUtilBase<Enum>
	{
		// Token: 0x060003CD RID: 973 RVA: 0x000113A0 File Offset: 0x0000F5A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1116464, XrefRangeEnd = 1116467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe EnumUtil()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<EnumUtil>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(EnumUtil.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060003CE RID: 974 RVA: 0x000113EB File Offset: 0x0000F5EB
		// Note: this type is marked as 'beforefieldinit'.
		static EnumUtil()
		{
			Il2CppClassPointerStore<EnumUtil>.NativeClassPtr = IL2CPP.GetIl2CppClass("ForieroEngine.dll", "ForieroEngine.EnumUtilities", "EnumUtil");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<EnumUtil>.NativeClassPtr);
			EnumUtil.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<EnumUtil>.NativeClassPtr, 100663640);
		}

		// Token: 0x060003CF RID: 975 RVA: 0x00011424 File Offset: 0x0000F624
		public EnumUtil(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000274 RID: 628
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;
	}
}
