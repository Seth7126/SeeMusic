using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace Function.Types
{
	// Token: 0x0200001E RID: 30
	[Serializable]
	public class Profile : Object
	{
		// Token: 0x06000108 RID: 264 RVA: 0x0000595C File Offset: 0x00003B5C
		[CallerCount(2066)]
		[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Profile()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<Profile>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Profile.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000109 RID: 265 RVA: 0x000059A8 File Offset: 0x00003BA8
		// Note: this type is marked as 'beforefieldinit'.
		static Profile()
		{
			Il2CppClassPointerStore<Profile>.NativeClassPtr = IL2CPP.GetIl2CppClass("Function.Runtime.dll", "Function.Types", "Profile");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Profile>.NativeClassPtr);
			Profile.NativeFieldInfoPtr_username = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Profile>.NativeClassPtr, "username");
			Profile.NativeFieldInfoPtr_created = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Profile>.NativeClassPtr, "created");
			Profile.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Profile>.NativeClassPtr, "name");
			Profile.NativeFieldInfoPtr_avatar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Profile>.NativeClassPtr, "avatar");
			Profile.NativeFieldInfoPtr_bio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Profile>.NativeClassPtr, "bio");
			Profile.NativeFieldInfoPtr_website = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Profile>.NativeClassPtr, "website");
			Profile.NativeFieldInfoPtr_github = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Profile>.NativeClassPtr, "github");
			Profile.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Profile>.NativeClassPtr, 100663339);
		}

		// Token: 0x0600010A RID: 266 RVA: 0x000025B8 File Offset: 0x000007B8
		public Profile(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600010B RID: 267 RVA: 0x00005A78 File Offset: 0x00003C78
		// (set) Token: 0x0600010C RID: 268 RVA: 0x00005AA1 File Offset: 0x00003CA1
		public unsafe string username
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Profile.NativeFieldInfoPtr_username);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Profile.NativeFieldInfoPtr_username), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600010D RID: 269 RVA: 0x00005AC8 File Offset: 0x00003CC8
		// (set) Token: 0x0600010E RID: 270 RVA: 0x00005AF1 File Offset: 0x00003CF1
		public unsafe string created
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Profile.NativeFieldInfoPtr_created);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Profile.NativeFieldInfoPtr_created), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600010F RID: 271 RVA: 0x00005B18 File Offset: 0x00003D18
		// (set) Token: 0x06000110 RID: 272 RVA: 0x00005B41 File Offset: 0x00003D41
		public unsafe string name
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Profile.NativeFieldInfoPtr_name);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Profile.NativeFieldInfoPtr_name), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00005B68 File Offset: 0x00003D68
		// (set) Token: 0x06000112 RID: 274 RVA: 0x00005B91 File Offset: 0x00003D91
		public unsafe string avatar
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Profile.NativeFieldInfoPtr_avatar);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Profile.NativeFieldInfoPtr_avatar), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000113 RID: 275 RVA: 0x00005BB8 File Offset: 0x00003DB8
		// (set) Token: 0x06000114 RID: 276 RVA: 0x00005BE1 File Offset: 0x00003DE1
		public unsafe string bio
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Profile.NativeFieldInfoPtr_bio);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Profile.NativeFieldInfoPtr_bio), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000115 RID: 277 RVA: 0x00005C08 File Offset: 0x00003E08
		// (set) Token: 0x06000116 RID: 278 RVA: 0x00005C31 File Offset: 0x00003E31
		public unsafe string website
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Profile.NativeFieldInfoPtr_website);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Profile.NativeFieldInfoPtr_website), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000117 RID: 279 RVA: 0x00005C58 File Offset: 0x00003E58
		// (set) Token: 0x06000118 RID: 280 RVA: 0x00005C81 File Offset: 0x00003E81
		public unsafe string github
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Profile.NativeFieldInfoPtr_github);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Profile.NativeFieldInfoPtr_github), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x040000A3 RID: 163
		private static readonly IntPtr NativeFieldInfoPtr_username;

		// Token: 0x040000A4 RID: 164
		private static readonly IntPtr NativeFieldInfoPtr_created;

		// Token: 0x040000A5 RID: 165
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x040000A6 RID: 166
		private static readonly IntPtr NativeFieldInfoPtr_avatar;

		// Token: 0x040000A7 RID: 167
		private static readonly IntPtr NativeFieldInfoPtr_bio;

		// Token: 0x040000A8 RID: 168
		private static readonly IntPtr NativeFieldInfoPtr_website;

		// Token: 0x040000A9 RID: 169
		private static readonly IntPtr NativeFieldInfoPtr_github;

		// Token: 0x040000AA RID: 170
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
