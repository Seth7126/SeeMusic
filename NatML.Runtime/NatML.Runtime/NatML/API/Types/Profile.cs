using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace NatML.API.Types
{
	// Token: 0x02000048 RID: 72
	[Serializable]
	public class Profile : Object
	{
		// Token: 0x06000388 RID: 904 RVA: 0x00011C04 File Offset: 0x0000FE04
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

		// Token: 0x06000389 RID: 905 RVA: 0x00011C50 File Offset: 0x0000FE50
		// Note: this type is marked as 'beforefieldinit'.
		static Profile()
		{
			Il2CppClassPointerStore<Profile>.NativeClassPtr = IL2CPP.GetIl2CppClass("NatML.Runtime.dll", "NatML.API.Types", "Profile");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Profile>.NativeClassPtr);
			Profile.NativeFieldInfoPtr_username = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Profile>.NativeClassPtr, "username");
			Profile.NativeFieldInfoPtr_email = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Profile>.NativeClassPtr, "email");
			Profile.NativeFieldInfoPtr_created = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Profile>.NativeClassPtr, "created");
			Profile.NativeFieldInfoPtr_name = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Profile>.NativeClassPtr, "name");
			Profile.NativeFieldInfoPtr_avatar = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Profile>.NativeClassPtr, "avatar");
			Profile.NativeFieldInfoPtr_bio = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Profile>.NativeClassPtr, "bio");
			Profile.NativeFieldInfoPtr_website = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Profile>.NativeClassPtr, "website");
			Profile.NativeFieldInfoPtr_github = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Profile>.NativeClassPtr, "github");
			Profile.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Profile>.NativeClassPtr, 100663616);
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00002833 File Offset: 0x00000A33
		public Profile(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600038B RID: 907 RVA: 0x00011D34 File Offset: 0x0000FF34
		// (set) Token: 0x0600038C RID: 908 RVA: 0x00011D5D File Offset: 0x0000FF5D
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

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x0600038D RID: 909 RVA: 0x00011D84 File Offset: 0x0000FF84
		// (set) Token: 0x0600038E RID: 910 RVA: 0x00011DAD File Offset: 0x0000FFAD
		public unsafe string email
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(Profile.NativeFieldInfoPtr_email);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(Profile.NativeFieldInfoPtr_email), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x0600038F RID: 911 RVA: 0x00011DD4 File Offset: 0x0000FFD4
		// (set) Token: 0x06000390 RID: 912 RVA: 0x00011DFD File Offset: 0x0000FFFD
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

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000391 RID: 913 RVA: 0x00011E24 File Offset: 0x00010024
		// (set) Token: 0x06000392 RID: 914 RVA: 0x00011E4D File Offset: 0x0001004D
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

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000393 RID: 915 RVA: 0x00011E74 File Offset: 0x00010074
		// (set) Token: 0x06000394 RID: 916 RVA: 0x00011E9D File Offset: 0x0001009D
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

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000395 RID: 917 RVA: 0x00011EC4 File Offset: 0x000100C4
		// (set) Token: 0x06000396 RID: 918 RVA: 0x00011EED File Offset: 0x000100ED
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

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000397 RID: 919 RVA: 0x00011F14 File Offset: 0x00010114
		// (set) Token: 0x06000398 RID: 920 RVA: 0x00011F3D File Offset: 0x0001013D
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

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000399 RID: 921 RVA: 0x00011F64 File Offset: 0x00010164
		// (set) Token: 0x0600039A RID: 922 RVA: 0x00011F8D File Offset: 0x0001018D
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

		// Token: 0x0400024B RID: 587
		private static readonly IntPtr NativeFieldInfoPtr_username;

		// Token: 0x0400024C RID: 588
		private static readonly IntPtr NativeFieldInfoPtr_email;

		// Token: 0x0400024D RID: 589
		private static readonly IntPtr NativeFieldInfoPtr_created;

		// Token: 0x0400024E RID: 590
		private static readonly IntPtr NativeFieldInfoPtr_name;

		// Token: 0x0400024F RID: 591
		private static readonly IntPtr NativeFieldInfoPtr_avatar;

		// Token: 0x04000250 RID: 592
		private static readonly IntPtr NativeFieldInfoPtr_bio;

		// Token: 0x04000251 RID: 593
		private static readonly IntPtr NativeFieldInfoPtr_website;

		// Token: 0x04000252 RID: 594
		private static readonly IntPtr NativeFieldInfoPtr_github;

		// Token: 0x04000253 RID: 595
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
