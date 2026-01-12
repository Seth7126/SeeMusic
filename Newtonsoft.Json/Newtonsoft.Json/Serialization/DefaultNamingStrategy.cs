using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x020000C7 RID: 199
	public class DefaultNamingStrategy : NamingStrategy
	{
		// Token: 0x060008F1 RID: 2289 RVA: 0x00031BD4 File Offset: 0x0002FDD4
		[CallerCount(0)]
		public unsafe override string ResolvePropertyName(string name)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), DefaultNamingStrategy.NativeMethodInfoPtr_ResolvePropertyName_Protected_Virtual_String_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060008F2 RID: 2290 RVA: 0x00031C44 File Offset: 0x0002FE44
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DefaultNamingStrategy()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DefaultNamingStrategy>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DefaultNamingStrategy.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060008F3 RID: 2291 RVA: 0x00031C90 File Offset: 0x0002FE90
		// Note: this type is marked as 'beforefieldinit'.
		static DefaultNamingStrategy()
		{
			Il2CppClassPointerStore<DefaultNamingStrategy>.NativeClassPtr = IL2CPP.GetIl2CppClass("Newtonsoft.Json.dll", "Newtonsoft.Json.Serialization", "DefaultNamingStrategy");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DefaultNamingStrategy>.NativeClassPtr);
			DefaultNamingStrategy.NativeMethodInfoPtr_ResolvePropertyName_Protected_Virtual_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultNamingStrategy>.NativeClassPtr, 100664433);
			DefaultNamingStrategy.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DefaultNamingStrategy>.NativeClassPtr, 100664434);
		}

		// Token: 0x060008F4 RID: 2292 RVA: 0x0002DDD4 File Offset: 0x0002BFD4
		public DefaultNamingStrategy(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x040006EE RID: 1774
		private static readonly IntPtr NativeMethodInfoPtr_ResolvePropertyName_Protected_Virtual_String_String_0;

		// Token: 0x040006EF RID: 1775
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
