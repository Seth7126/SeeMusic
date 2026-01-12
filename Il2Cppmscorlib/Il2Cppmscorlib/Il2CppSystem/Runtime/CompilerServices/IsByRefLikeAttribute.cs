using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x02000577 RID: 1399
	public sealed class IsByRefLikeAttribute : Attribute
	{
		// Token: 0x0600434B RID: 17227 RVA: 0x0016BCC4 File Offset: 0x00169EC4
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe IsByRefLikeAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<IsByRefLikeAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IsByRefLikeAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600434C RID: 17228 RVA: 0x0016BD0F File Offset: 0x00169F0F
		// Note: this type is marked as 'beforefieldinit'.
		static IsByRefLikeAttribute()
		{
			Il2CppClassPointerStore<IsByRefLikeAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "IsByRefLikeAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<IsByRefLikeAttribute>.NativeClassPtr);
			IsByRefLikeAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<IsByRefLikeAttribute>.NativeClassPtr, 100672236);
		}

		// Token: 0x0600434D RID: 17229 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public IsByRefLikeAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04003850 RID: 14416
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
