using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace NatML.API.Services
{
	// Token: 0x02000065 RID: 101
	public sealed class UserInput : Object
	{
		// Token: 0x060004CA RID: 1226 RVA: 0x0001675C File Offset: 0x0001495C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UserInput()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UserInput>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserInput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x000167A8 File Offset: 0x000149A8
		// Note: this type is marked as 'beforefieldinit'.
		static UserInput()
		{
			Il2CppClassPointerStore<UserInput>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Services", "UserInput");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UserInput>.NativeClassPtr);
			UserInput.NativeFieldInfoPtr_username = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserInput>.NativeClassPtr, "username");
			UserInput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserInput>.NativeClassPtr, 100663673);
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x00002833 File Offset: 0x00000A33
		public UserInput(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x00016800 File Offset: 0x00014A00
		// (set) Token: 0x060004CE RID: 1230 RVA: 0x00016829 File Offset: 0x00014A29
		public unsafe string username
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserInput.NativeFieldInfoPtr_username);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserInput.NativeFieldInfoPtr_username), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040002EF RID: 751
		private static readonly IntPtr NativeFieldInfoPtr_username;

		// Token: 0x040002F0 RID: 752
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
