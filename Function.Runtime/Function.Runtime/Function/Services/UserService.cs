using System;
using Function.Graph;
using Function.Types;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using Il2CppSystem.Threading.Tasks;

namespace Function.Services
{
	// Token: 0x02000043 RID: 67
	public sealed class UserService : Object
	{
		// Token: 0x060002BA RID: 698 RVA: 0x0000BCF4 File Offset: 0x00009EF4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1142613, XrefRangeEnd = 1142616, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<User> Retrieve()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserService.NativeMethodInfoPtr_Retrieve_Public_Task_1_User_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<User>>(intPtr3) : null;
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0000BD4C File Offset: 0x00009F4C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1142616, XrefRangeEnd = 1142638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<Profile> Retrieve(string username)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(username);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserService.NativeMethodInfoPtr_Retrieve_Public_Task_1_Profile_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<Profile>>(intPtr3) : null;
			}
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0000BDBC File Offset: 0x00009FBC
		[CallerCount(194)]
		[CachedScanResults(RefRangeStart = 19579, RefRangeEnd = 19773, XrefRangeStart = 19579, XrefRangeEnd = 19773, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe UserService(IGraphClient client)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UserService>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(client);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserService.NativeMethodInfoPtr__ctor_Internal_Void_IGraphClient_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000BE20 File Offset: 0x0000A020
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1142671, RefRangeEnd = 1142673, XrefRangeStart = 1142638, XrefRangeEnd = 1142671, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<T> Retrieve<T>(string username = null)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(username);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserService.MethodInfoStoreGeneric_Retrieve_Private_Task_1_T_String_0<T>.Pointer, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<T>>(intPtr3) : null;
			}
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0000BE90 File Offset: 0x0000A090
		// Note: this type is marked as 'beforefieldinit'.
		static UserService()
		{
			Il2CppClassPointerStore<UserService>.NativeClassPtr = IL2CPP.GetIl2CppClass("Function.Runtime.dll", "Function.Services", "UserService");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UserService>.NativeClassPtr);
			UserService.NativeFieldInfoPtr_client = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserService>.NativeClassPtr, "client");
			UserService.NativeFieldInfoPtr_ProfileFields = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserService>.NativeClassPtr, "ProfileFields");
			UserService.NativeFieldInfoPtr_UserFields = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserService>.NativeClassPtr, "UserFields");
			UserService.NativeMethodInfoPtr_Retrieve_Public_Task_1_User_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserService>.NativeClassPtr, 100663410);
			UserService.NativeMethodInfoPtr_Retrieve_Public_Task_1_Profile_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserService>.NativeClassPtr, 100663411);
			UserService.NativeMethodInfoPtr__ctor_Internal_Void_IGraphClient_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserService>.NativeClassPtr, 100663412);
			UserService.NativeMethodInfoPtr_Retrieve_Private_Task_1_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserService>.NativeClassPtr, 100663413);
		}

		// Token: 0x060002BF RID: 703 RVA: 0x000025B8 File Offset: 0x000007B8
		public UserService(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x0000BF4C File Offset: 0x0000A14C
		// (set) Token: 0x060002C1 RID: 705 RVA: 0x0000BF80 File Offset: 0x0000A180
		public unsafe IGraphClient client
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserService.NativeFieldInfoPtr_client);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IGraphClient>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserService.NativeFieldInfoPtr_client), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x0000BFA8 File Offset: 0x0000A1A8
		// (set) Token: 0x060002C3 RID: 707 RVA: 0x0000BFC8 File Offset: 0x0000A1C8
		public unsafe static string ProfileFields
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UserService.NativeFieldInfoPtr_ProfileFields, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UserService.NativeFieldInfoPtr_ProfileFields, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x0000BFE0 File Offset: 0x0000A1E0
		// (set) Token: 0x060002C5 RID: 709 RVA: 0x0000C000 File Offset: 0x0000A200
		public unsafe static string UserFields
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(UserService.NativeFieldInfoPtr_UserFields, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(UserService.NativeFieldInfoPtr_UserFields, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x0400017E RID: 382
		private static readonly IntPtr NativeFieldInfoPtr_client;

		// Token: 0x0400017F RID: 383
		private static readonly IntPtr NativeFieldInfoPtr_ProfileFields;

		// Token: 0x04000180 RID: 384
		private static readonly IntPtr NativeFieldInfoPtr_UserFields;

		// Token: 0x04000181 RID: 385
		private static readonly IntPtr NativeMethodInfoPtr_Retrieve_Public_Task_1_User_0;

		// Token: 0x04000182 RID: 386
		private static readonly IntPtr NativeMethodInfoPtr_Retrieve_Public_Task_1_Profile_String_0;

		// Token: 0x04000183 RID: 387
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IGraphClient_0;

		// Token: 0x04000184 RID: 388
		private static readonly IntPtr NativeMethodInfoPtr_Retrieve_Private_Task_1_T_String_0;

		// Token: 0x02000044 RID: 68
		public sealed class UserInput : Object
		{
			// Token: 0x060002C6 RID: 710 RVA: 0x0000C018 File Offset: 0x0000A218
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe UserInput()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<UserService.UserInput>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(UserService.UserInput.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060002C7 RID: 711 RVA: 0x0000C064 File Offset: 0x0000A264
			// Note: this type is marked as 'beforefieldinit'.
			static UserInput()
			{
				Il2CppClassPointerStore<UserService.UserInput>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<UserService>.NativeClassPtr, "UserInput");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<UserService.UserInput>.NativeClassPtr);
				UserService.UserInput.NativeFieldInfoPtr_username = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<UserService.UserInput>.NativeClassPtr, "username");
				UserService.UserInput.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<UserService.UserInput>.NativeClassPtr, 100663414);
			}

			// Token: 0x060002C8 RID: 712 RVA: 0x000025B8 File Offset: 0x000007B8
			public UserInput(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x170000E9 RID: 233
			// (get) Token: 0x060002C9 RID: 713 RVA: 0x0000C0B8 File Offset: 0x0000A2B8
			// (set) Token: 0x060002CA RID: 714 RVA: 0x0000C0E1 File Offset: 0x0000A2E1
			public unsafe string username
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserService.UserInput.NativeFieldInfoPtr_username);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(UserService.UserInput.NativeFieldInfoPtr_username), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000185 RID: 389
			private static readonly IntPtr NativeFieldInfoPtr_username;

			// Token: 0x04000186 RID: 390
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
		}

		// Token: 0x02000045 RID: 69
		private sealed class MethodInfoStoreGeneric_Retrieve_Private_Task_1_T_String_0<T>
		{
			// Token: 0x04000187 RID: 391
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(UserService.NativeMethodInfoPtr_Retrieve_Private_Task_1_T_String_0, Il2CppClassPointerStore<UserService>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
