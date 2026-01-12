using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020001C7 RID: 455
	public class MonoLimitationAttribute : MonoTODOAttribute
	{
		// Token: 0x060015BC RID: 5564 RVA: 0x00085E04 File Offset: 0x00084004
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoLimitationAttribute(string comment)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoLimitationAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(comment);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoLimitationAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060015BD RID: 5565 RVA: 0x00085E66 File Offset: 0x00084066
		// Note: this type is marked as 'beforefieldinit'.
		static MonoLimitationAttribute()
		{
			Il2CppClassPointerStore<MonoLimitationAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "MonoLimitationAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoLimitationAttribute>.NativeClassPtr);
			MonoLimitationAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoLimitationAttribute>.NativeClassPtr, 100666742);
		}

		// Token: 0x060015BE RID: 5566 RVA: 0x00085E9F File Offset: 0x0008409F
		public MonoLimitationAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001413 RID: 5139
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
