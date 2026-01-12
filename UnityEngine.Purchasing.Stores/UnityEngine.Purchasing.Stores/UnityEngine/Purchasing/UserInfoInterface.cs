using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Purchasing
{
	// Token: 0x02000075 RID: 117
	public class UserInfoInterface : Object
	{
		// Token: 0x06000464 RID: 1124 RVA: 0x000155E4 File Offset: 0x000137E4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1065902, XrefRangeEnd = 1065918, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Type GetClassType()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserInfoInterface.NativeMethodInfoPtr_GetClassType_Internal_Static_Type_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Type>(intPtr3) : null;
		}

		// Token: 0x06000465 RID: 1125 RVA: 0x0001562C File Offset: 0x0001382C
		// Note: this type is marked as 'beforefieldinit'.
		static UserInfoInterface()
		{
			Il2CppClassPointerStore<UserInfoInterface>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.Purchasing.Stores.dll", "UnityEngine.Purchasing", "UserInfoInterface");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UserInfoInterface>.NativeClassPtr);
			UserInfoInterface.NativeFieldInfoPtr_s_typeCache = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserInfoInterface>.NativeClassPtr, "s_typeCache");
			UserInfoInterface.NativeMethodInfoPtr_GetClassType_Internal_Static_Type_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserInfoInterface>.NativeClassPtr, 100663700);
		}

		// Token: 0x06000466 RID: 1126 RVA: 0x00002510 File Offset: 0x00000710
		public UserInfoInterface(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x00015684 File Offset: 0x00013884
		// (set) Token: 0x06000468 RID: 1128 RVA: 0x000156AF File Offset: 0x000138AF
		public unsafe static Type s_typeCache
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UserInfoInterface.NativeFieldInfoPtr_s_typeCache, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UserInfoInterface.NativeFieldInfoPtr_s_typeCache, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000291 RID: 657
		private static readonly IntPtr NativeFieldInfoPtr_s_typeCache;

		// Token: 0x04000292 RID: 658
		private static readonly IntPtr NativeMethodInfoPtr_GetClassType_Internal_Static_Type_0;
	}
}
