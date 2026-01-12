using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Configuration;

namespace Il2CppSystem.Net.Configuration
{
	// Token: 0x02000380 RID: 896
	public sealed class Ipv6Element : ConfigurationElement
	{
		// Token: 0x060032F4 RID: 13044 RVA: 0x00102EEC File Offset: 0x001010EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619843, XrefRangeEnd = 619846, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Ipv6Element()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Ipv6Element>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Ipv6Element.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000F9B RID: 3995
		// (get) Token: 0x060032F5 RID: 13045 RVA: 0x00102F38 File Offset: 0x00101138
		public unsafe override ConfigurationPropertyCollection Properties
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619846, XrefRangeEnd = 619849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Ipv6Element.NativeMethodInfoPtr_get_Properties_Protected_Virtual_get_ConfigurationPropertyCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConfigurationPropertyCollection>(intPtr3) : null;
			}
		}

		// Token: 0x060032F6 RID: 13046 RVA: 0x00102F90 File Offset: 0x00101190
		// Note: this type is marked as 'beforefieldinit'.
		static Ipv6Element()
		{
			Il2CppClassPointerStore<Ipv6Element>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Configuration", "Ipv6Element");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Ipv6Element>.NativeClassPtr);
			Ipv6Element.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Ipv6Element>.NativeClassPtr, 100669574);
			Ipv6Element.NativeMethodInfoPtr_get_Properties_Protected_Virtual_get_ConfigurationPropertyCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Ipv6Element>.NativeClassPtr, 100669575);
		}

		// Token: 0x060032F7 RID: 13047 RVA: 0x0010293D File Offset: 0x00100B3D
		public Ipv6Element(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002788 RID: 10120
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002789 RID: 10121
		private static readonly IntPtr NativeMethodInfoPtr_get_Properties_Protected_Virtual_get_ConfigurationPropertyCollection_0;
	}
}
