using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;

namespace Il2CppSystem.Runtime.Remoting.Messaging
{
	// Token: 0x0200049A RID: 1178
	public class MCMDictionary : MessageDictionary
	{
		// Token: 0x060038F0 RID: 14576 RVA: 0x0013B520 File Offset: 0x00139720
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1325761, RefRangeEnd = 1325763, XrefRangeStart = 1325754, XrefRangeEnd = 1325761, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe MCMDictionary(IMethodMessage message)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<MCMDictionary>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(message);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(MCMDictionary.NativeMethodInfoPtr__ctor_Public_Void_IMethodMessage_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060038F1 RID: 14577 RVA: 0x0013B584 File Offset: 0x00139784
		// Note: this type is marked as 'beforefieldinit'.
		static MCMDictionary()
		{
			Il2CppClassPointerStore<MCMDictionary>.NativeClassPtr = IL2CPP.GetIl2CppClass("mscorlib.dll", "System.Runtime.Remoting.Messaging", "MCMDictionary");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<MCMDictionary>.NativeClassPtr);
			MCMDictionary.NativeFieldInfoPtr_InternalKeys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<MCMDictionary>.NativeClassPtr, "InternalKeys");
			MCMDictionary.NativeMethodInfoPtr__ctor_Public_Void_IMethodMessage_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<MCMDictionary>.NativeClassPtr, 100671205);
		}

		// Token: 0x060038F2 RID: 14578 RVA: 0x00138D68 File Offset: 0x00136F68
		public MCMDictionary(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000CE9 RID: 3305
		// (get) Token: 0x060038F3 RID: 14579 RVA: 0x0013B5DC File Offset: 0x001397DC
		// (set) Token: 0x060038F4 RID: 14580 RVA: 0x0013B607 File Offset: 0x00139807
		public unsafe static Il2CppStringArray InternalKeys
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(MCMDictionary.NativeFieldInfoPtr_InternalKeys, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(MCMDictionary.NativeFieldInfoPtr_InternalKeys, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040030BF RID: 12479
		private static readonly IntPtr NativeFieldInfoPtr_InternalKeys;

		// Token: 0x040030C0 RID: 12480
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_IMethodMessage_0;
	}
}
