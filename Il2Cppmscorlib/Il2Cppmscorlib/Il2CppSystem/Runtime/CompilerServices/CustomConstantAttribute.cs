using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.CompilerServices
{
	// Token: 0x0200056C RID: 1388
	[Serializable]
	public class CustomConstantAttribute : Attribute
	{
		// Token: 0x17000FEC RID: 4076
		// (get) Token: 0x06004313 RID: 17171 RVA: 0x0016AEE4 File Offset: 0x001690E4
		public unsafe virtual Object Value
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), CustomConstantAttribute.NativeMethodInfoPtr_get_Value_Public_Abstract_Virtual_New_get_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Object>(intPtr3) : null;
			}
		}

		// Token: 0x06004314 RID: 17172 RVA: 0x0016AF48 File Offset: 0x00169148
		[CallerCount(153)]
		[CachedScanResults(RefRangeStart = 52616, RefRangeEnd = 52769, XrefRangeStart = 52616, XrefRangeEnd = 52769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe CustomConstantAttribute()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<CustomConstantAttribute>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(CustomConstantAttribute.NativeMethodInfoPtr__ctor_Protected_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06004315 RID: 17173 RVA: 0x0016AF94 File Offset: 0x00169194
		// Note: this type is marked as 'beforefieldinit'.
		static CustomConstantAttribute()
		{
			Il2CppClassPointerStore<CustomConstantAttribute>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.CompilerServices", "CustomConstantAttribute");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<CustomConstantAttribute>.NativeClassPtr);
			CustomConstantAttribute.NativeMethodInfoPtr_get_Value_Public_Abstract_Virtual_New_get_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomConstantAttribute>.NativeClassPtr, 100672215);
			CustomConstantAttribute.NativeMethodInfoPtr__ctor_Protected_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<CustomConstantAttribute>.NativeClassPtr, 100672216);
		}

		// Token: 0x06004316 RID: 17174 RVA: 0x0000B3A7 File Offset: 0x000095A7
		public CustomConstantAttribute(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x04003835 RID: 14389
		private static readonly IntPtr NativeMethodInfoPtr_get_Value_Public_Abstract_Virtual_New_get_Object_0;

		// Token: 0x04003836 RID: 14390
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Protected_Void_0;
	}
}
