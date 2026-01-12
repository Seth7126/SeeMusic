using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Il2CppSystem
{
	// Token: 0x02000143 RID: 323
	public sealed class SerializableAttribute : Attribute
	{
		// Token: 0x06001073 RID: 4211 RVA: 0x00063464 File Offset: 0x00061664
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SerializableAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SerializableAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SerializableAttribute.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06001074 RID: 4212 RVA: 0x000634AF File Offset: 0x000616AF
		// Note: this type is marked as 'beforefieldinit'.
		static SerializableAttribute()
		{
			Il2CppClassPointerStore<SerializableAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System", "SerializableAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SerializableAttribute>.NativeClassPtr);
			SerializableAttribute.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SerializableAttribute>.NativeClassPtr, 100665837);
		}

		// Token: 0x06001075 RID: 4213 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public SerializableAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04000F03 RID: 3843
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
