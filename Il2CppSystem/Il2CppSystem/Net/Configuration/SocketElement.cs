using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Configuration;

namespace Il2CppSystem.Net.Configuration
{
	// Token: 0x02000385 RID: 901
	public sealed class SocketElement : ConfigurationElement
	{
		// Token: 0x06003307 RID: 13063 RVA: 0x0010336C File Offset: 0x0010156C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619870, XrefRangeEnd = 619873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe SocketElement()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SocketElement>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketElement.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000F9F RID: 3999
		// (get) Token: 0x06003308 RID: 13064 RVA: 0x001033B8 File Offset: 0x001015B8
		public unsafe override ConfigurationPropertyCollection Properties
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 619873, XrefRangeEnd = 619876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SocketElement.NativeMethodInfoPtr_get_Properties_Protected_Virtual_get_ConfigurationPropertyCollection_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ConfigurationPropertyCollection>(intPtr3) : null;
			}
		}

		// Token: 0x06003309 RID: 13065 RVA: 0x00103410 File Offset: 0x00101610
		// Note: this type is marked as 'beforefieldinit'.
		static SocketElement()
		{
			Il2CppClassPointerStore<SocketElement>.NativeClassPtr = IL2CPP.GetIl2CppClass("System.dll", "System.Net.Configuration", "SocketElement");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SocketElement>.NativeClassPtr);
			SocketElement.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketElement>.NativeClassPtr, 100669583);
			SocketElement.NativeMethodInfoPtr_get_Properties_Protected_Virtual_get_ConfigurationPropertyCollection_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SocketElement>.NativeClassPtr, 100669584);
		}

		// Token: 0x0600330A RID: 13066 RVA: 0x0010293D File Offset: 0x00100B3D
		public SocketElement(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04002791 RID: 10129
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04002792 RID: 10130
		private static readonly IntPtr NativeMethodInfoPtr_get_Properties_Protected_Virtual_get_ConfigurationPropertyCollection_0;
	}
}
