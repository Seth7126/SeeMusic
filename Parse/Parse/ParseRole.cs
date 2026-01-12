using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Text.RegularExpressions;

namespace Parse
{
	// Token: 0x0200009B RID: 155
	public class ParseRole : ParseObject
	{
		// Token: 0x0600055A RID: 1370 RVA: 0x0001E560 File Offset: 0x0001C760
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016761, XrefRangeEnd = 1016769, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseRole()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseRole>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRole.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x0001E5AC File Offset: 0x0001C7AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016769, XrefRangeEnd = 1016790, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseRole(string name, ParseACL acl)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseRole>.NativeClassPtr))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(acl);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRole.NativeMethodInfoPtr__ctor_Public_Void_String_ParseACL_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x0600055C RID: 1372 RVA: 0x0001E628 File Offset: 0x0001C828
		// (set) Token: 0x0600055D RID: 1373 RVA: 0x0001E674 File Offset: 0x0001C874
		public unsafe string Name
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016790, XrefRangeEnd = 1016795, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRole.NativeMethodInfoPtr_get_Name_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016795, XrefRangeEnd = 1016800, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRole.NativeMethodInfoPtr_set_Name_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x0600055E RID: 1374 RVA: 0x0001E6D0 File Offset: 0x0001C8D0
		public unsafe ParseRelation<ParseUser> Users
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016800, XrefRangeEnd = 1016805, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRole.NativeMethodInfoPtr_get_Users_Public_get_ParseRelation_1_ParseUser_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseRelation<ParseUser>>(intPtr3) : null;
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x0001E728 File Offset: 0x0001C928
		public unsafe ParseRelation<ParseRole> Roles
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016805, XrefRangeEnd = 1016810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRole.NativeMethodInfoPtr_get_Roles_Public_get_ParseRelation_1_ParseRole_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseRelation<ParseRole>>(intPtr3) : null;
			}
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x0001E780 File Offset: 0x0001C980
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016810, XrefRangeEnd = 1016824, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void OnSettingValue(ref string key, ref Object value)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			IntPtr intPtr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				ref IntPtr ptr2 = ref *ptr;
				intPtr = IL2CPP.ManagedStringToIl2Cpp(key);
				ptr2 = &intPtr;
			}
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = IL2CPP.Il2CppObjectBaseToPtr(value);
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseRole.NativeMethodInfoPtr_OnSettingValue_Internal_Virtual_Void_byref_String_byref_Object_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			key = IL2CPP.Il2CppStringToManaged(intPtr);
			IntPtr intPtr5 = intPtr2;
			value = ((intPtr5 == 0) ? null : new Object(intPtr5));
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x0001E834 File Offset: 0x0001CA34
		public unsafe static ParseQuery<ParseRole> Query
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016824, XrefRangeEnd = 1016830, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseRole.NativeMethodInfoPtr_get_Query_Public_Static_get_ParseQuery_1_ParseRole_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<ParseRole>>(intPtr3) : null;
			}
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x0001E87C File Offset: 0x0001CA7C
		// Note: this type is marked as 'beforefieldinit'.
		static ParseRole()
		{
			Il2CppClassPointerStore<ParseRole>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse", "ParseRole");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseRole>.NativeClassPtr);
			ParseRole.NativeFieldInfoPtr_namePattern = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseRole>.NativeClassPtr, "namePattern");
			ParseRole.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRole>.NativeClassPtr, 100663964);
			ParseRole.NativeMethodInfoPtr__ctor_Public_Void_String_ParseACL_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRole>.NativeClassPtr, 100663965);
			ParseRole.NativeMethodInfoPtr_get_Name_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRole>.NativeClassPtr, 100663966);
			ParseRole.NativeMethodInfoPtr_set_Name_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRole>.NativeClassPtr, 100663967);
			ParseRole.NativeMethodInfoPtr_get_Users_Public_get_ParseRelation_1_ParseUser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRole>.NativeClassPtr, 100663968);
			ParseRole.NativeMethodInfoPtr_get_Roles_Public_get_ParseRelation_1_ParseRole_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRole>.NativeClassPtr, 100663969);
			ParseRole.NativeMethodInfoPtr_OnSettingValue_Internal_Virtual_Void_byref_String_byref_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRole>.NativeClassPtr, 100663970);
			ParseRole.NativeMethodInfoPtr_get_Query_Public_Static_get_ParseQuery_1_ParseRole_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseRole>.NativeClassPtr, 100663971);
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x0000C4AC File Offset: 0x0000A6AC
		public ParseRole(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x0001E960 File Offset: 0x0001CB60
		// (set) Token: 0x06000565 RID: 1381 RVA: 0x0001E98B File Offset: 0x0001CB8B
		public unsafe static Regex namePattern
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseRole.NativeFieldInfoPtr_namePattern, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Regex>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseRole.NativeFieldInfoPtr_namePattern, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040003E9 RID: 1001
		private static readonly IntPtr NativeFieldInfoPtr_namePattern;

		// Token: 0x040003EA RID: 1002
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x040003EB RID: 1003
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_String_ParseACL_0;

		// Token: 0x040003EC RID: 1004
		private static readonly IntPtr NativeMethodInfoPtr_get_Name_Public_get_String_0;

		// Token: 0x040003ED RID: 1005
		private static readonly IntPtr NativeMethodInfoPtr_set_Name_Public_set_Void_String_0;

		// Token: 0x040003EE RID: 1006
		private static readonly IntPtr NativeMethodInfoPtr_get_Users_Public_get_ParseRelation_1_ParseUser_0;

		// Token: 0x040003EF RID: 1007
		private static readonly IntPtr NativeMethodInfoPtr_get_Roles_Public_get_ParseRelation_1_ParseRole_0;

		// Token: 0x040003F0 RID: 1008
		private static readonly IntPtr NativeMethodInfoPtr_OnSettingValue_Internal_Virtual_Void_byref_String_byref_Object_0;

		// Token: 0x040003F1 RID: 1009
		private static readonly IntPtr NativeMethodInfoPtr_get_Query_Public_Static_get_ParseQuery_1_ParseRole_0;
	}
}
