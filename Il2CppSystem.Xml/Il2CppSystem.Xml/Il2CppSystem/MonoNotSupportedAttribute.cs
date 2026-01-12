using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000006 RID: 6
	public class MonoNotSupportedAttribute : MonoTODOAttribute
	{
		// Token: 0x06000013 RID: 19 RVA: 0x00002484 File Offset: 0x00000684
		[CallerCount(20)]
		[CachedScanResults(RefRangeStart = 492325, RefRangeEnd = 492345, XrefRangeStart = 492325, XrefRangeEnd = 492345, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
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

		// Token: 0x06000014 RID: 20 RVA: 0x000024E6 File Offset: 0x000006E6
		// Note: this type is marked as 'beforefieldinit'.
		static MonoNotSupportedAttribute()
		{
			Il2CppClassPointerStore<MonoNotSupportedAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.Xml.dll", "System", "MonoNotSupportedAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MonoNotSupportedAttribute>.NativeClassPtr);
			MonoNotSupportedAttribute.NativeMethodInfoPtr__ctor_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MonoNotSupportedAttribute>.NativeClassPtr, 100663303);
		}

		// Token: 0x06000015 RID: 21 RVA: 0x0000251F File Offset: 0x0000071F
		public MonoNotSupportedAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000008 RID: 8
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_0;
	}
}
