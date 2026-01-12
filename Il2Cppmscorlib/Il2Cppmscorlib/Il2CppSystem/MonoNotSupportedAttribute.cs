using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x020001C8 RID: 456
	public class MonoNotSupportedAttribute : MonoTODOAttribute
	{
		// Token: 0x060015BF RID: 5567 RVA: 0x00085EA8 File Offset: 0x000840A8
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MonoNotSupportedAttribute(string comment)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MonoNotSupportedAttribute>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(comment);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MonoNotSupportedAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060015C0 RID: 5568 RVA: 0x00085F0A File Offset: 0x0008410A
		// Note: this type is marked as 'beforefieldinit'.
		static MonoNotSupportedAttribute()
		{
			Il2CppClassPointerStore<MonoNotSupportedAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "MonoNotSupportedAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoNotSupportedAttribute>.NativeClassPtr);
			MonoNotSupportedAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoNotSupportedAttribute>.NativeClassPtr, 100666743);
		}

		// Token: 0x060015C1 RID: 5569 RVA: 0x00085E9F File Offset: 0x0008409F
		public MonoNotSupportedAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04001414 RID: 5140
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
