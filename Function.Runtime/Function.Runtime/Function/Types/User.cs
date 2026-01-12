using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;

namespace Function.Types
{
	// Token: 0x02000021 RID: 33
	[Serializable]
	public class User : Profile
	{
		// Token: 0x06000123 RID: 291 RVA: 0x00005F94 File Offset: 0x00004194
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe User()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<User>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(User.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00005FE0 File Offset: 0x000041E0
		// Note: this type is marked as 'beforefieldinit'.
		static User()
		{
			Il2CppClassPointerStore<User>.NativeClassPtr = IL2CPP.GetIl2CppClass("Function.Runtime.dll", "Function.Types", "User");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<User>.NativeClassPtr);
			User.NativeFieldInfoPtr_email = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<User>.NativeClassPtr, "email");
			User.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<User>.NativeClassPtr, 100663344);
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00006038 File Offset: 0x00004238
		public User(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000126 RID: 294 RVA: 0x00006044 File Offset: 0x00004244
		// (set) Token: 0x06000127 RID: 295 RVA: 0x0000606D File Offset: 0x0000426D
		public unsafe string email
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(User.NativeFieldInfoPtr_email);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(User.NativeFieldInfoPtr_email), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040000B5 RID: 181
		private static readonly IntPtr NativeFieldInfoPtr_email;

		// Token: 0x040000B6 RID: 182
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
