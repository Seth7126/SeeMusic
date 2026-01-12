using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace Parse
{
	// Token: 0x0200000B RID: 11
	public class ParseACL : Object
	{
		// Token: 0x0600005B RID: 91 RVA: 0x00004840 File Offset: 0x00002A40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1008201, RefRangeEnd = 1008202, XrefRangeStart = 1008111, XrefRangeEnd = 1008201, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseACL(IDictionary<string, Object> jsonObject)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseACL>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(jsonObject);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.NativeMethodInfoPtr__ctor_Internal_Void_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x000048A4 File Offset: 0x00002AA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008202, XrefRangeEnd = 1008216, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseACL()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseACL>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x000048F0 File Offset: 0x00002AF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008216, XrefRangeEnd = 1008237, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseACL(ParseUser owner)
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseACL>.NativeClassPtr))
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(owner);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.NativeMethodInfoPtr__ctor_Public_Void_ParseUser_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00004954 File Offset: 0x00002B54
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008237, XrefRangeEnd = 1008289, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe virtual IDictionary<string, Object> Parse_Common_Internal_IJsonConvertible_ToJSON()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.NativeMethodInfoPtr_Parse_Common_Internal_IJsonConvertible_ToJSON_Private_Virtual_Final_New_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr3) : null;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x000049AC File Offset: 0x00002BAC
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1008293, RefRangeEnd = 1008305, XrefRangeStart = 1008289, XrefRangeEnd = 1008293, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetAccess(ParseACL.AccessKind kind, string userId, bool allowed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kind;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(userId);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.NativeMethodInfoPtr_SetAccess_Private_Void_AccessKind_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00004A2C File Offset: 0x00002C2C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008305, XrefRangeEnd = 1008324, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetAccess(ParseACL.AccessKind kind, string userId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref kind;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(userId);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.NativeMethodInfoPtr_GetAccess_Private_Boolean_AccessKind_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00004AA8 File Offset: 0x00002CA8
		// (set) Token: 0x06000062 RID: 98 RVA: 0x00004AF8 File Offset: 0x00002CF8
		public unsafe bool PublicReadAccess
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008324, XrefRangeEnd = 1008337, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.NativeMethodInfoPtr_get_PublicReadAccess_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008337, XrefRangeEnd = 1008340, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.NativeMethodInfoPtr_set_PublicReadAccess_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00004B4C File Offset: 0x00002D4C
		// (set) Token: 0x06000064 RID: 100 RVA: 0x00004B9C File Offset: 0x00002D9C
		public unsafe bool PublicWriteAccess
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008340, XrefRangeEnd = 1008353, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.NativeMethodInfoPtr_get_PublicWriteAccess_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008353, XrefRangeEnd = 1008356, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.NativeMethodInfoPtr_set_PublicWriteAccess_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00004BF0 File Offset: 0x00002DF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008356, XrefRangeEnd = 1008357, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetReadAccess(string userId, bool allowed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(userId);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.NativeMethodInfoPtr_SetReadAccess_Public_Void_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00004C5C File Offset: 0x00002E5C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008357, XrefRangeEnd = 1008361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetReadAccess(ParseUser user, bool allowed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(user);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.NativeMethodInfoPtr_SetReadAccess_Public_Void_ParseUser_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00004CC8 File Offset: 0x00002EC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008361, XrefRangeEnd = 1008362, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetWriteAccess(string userId, bool allowed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(userId);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.NativeMethodInfoPtr_SetWriteAccess_Public_Void_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00004D34 File Offset: 0x00002F34
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008362, XrefRangeEnd = 1008366, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetWriteAccess(ParseUser user, bool allowed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(user);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.NativeMethodInfoPtr_SetWriteAccess_Public_Void_ParseUser_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00004DA0 File Offset: 0x00002FA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008366, XrefRangeEnd = 1008377, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetReadAccess(string userId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(userId);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.NativeMethodInfoPtr_GetReadAccess_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00004E08 File Offset: 0x00003008
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008377, XrefRangeEnd = 1008391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetReadAccess(ParseUser user)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(user);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.NativeMethodInfoPtr_GetReadAccess_Public_Boolean_ParseUser_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00004E70 File Offset: 0x00003070
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008391, XrefRangeEnd = 1008402, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetWriteAccess(string userId)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(userId);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.NativeMethodInfoPtr_GetWriteAccess_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00004ED8 File Offset: 0x000030D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008402, XrefRangeEnd = 1008416, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetWriteAccess(ParseUser user)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(user);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.NativeMethodInfoPtr_GetWriteAccess_Public_Boolean_ParseUser_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00004F40 File Offset: 0x00003140
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008416, XrefRangeEnd = 1008420, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRoleReadAccess(string roleName, bool allowed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(roleName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.NativeMethodInfoPtr_SetRoleReadAccess_Public_Void_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00004FAC File Offset: 0x000031AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008420, XrefRangeEnd = 1008429, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRoleReadAccess(ParseRole role, bool allowed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(role);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.NativeMethodInfoPtr_SetRoleReadAccess_Public_Void_ParseRole_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00005018 File Offset: 0x00003218
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008429, XrefRangeEnd = 1008443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetRoleReadAccess(string roleName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(roleName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.NativeMethodInfoPtr_GetRoleReadAccess_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00005080 File Offset: 0x00003280
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008443, XrefRangeEnd = 1008462, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetRoleReadAccess(ParseRole role)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(role);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.NativeMethodInfoPtr_GetRoleReadAccess_Public_Boolean_ParseRole_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000050E8 File Offset: 0x000032E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008462, XrefRangeEnd = 1008466, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRoleWriteAccess(string roleName, bool allowed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(roleName);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.NativeMethodInfoPtr_SetRoleWriteAccess_Public_Void_String_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00005154 File Offset: 0x00003354
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008466, XrefRangeEnd = 1008475, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetRoleWriteAccess(ParseRole role, bool allowed)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(role);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref allowed;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.NativeMethodInfoPtr_SetRoleWriteAccess_Public_Void_ParseRole_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000051C0 File Offset: 0x000033C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008475, XrefRangeEnd = 1008489, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetRoleWriteAccess(string roleName)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(roleName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.NativeMethodInfoPtr_GetRoleWriteAccess_Public_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00005228 File Offset: 0x00003428
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008489, XrefRangeEnd = 1008508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool GetRoleWriteAccess(ParseRole role)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(role);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.NativeMethodInfoPtr_GetRoleWriteAccess_Public_Boolean_ParseRole_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00005290 File Offset: 0x00003490
		// Note: this type is marked as 'beforefieldinit'.
		static ParseACL()
		{
			Il2CppClassPointerStore<ParseACL>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse", "ParseACL");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseACL>.NativeClassPtr);
			ParseACL.NativeFieldInfoPtr_publicName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseACL>.NativeClassPtr, "publicName");
			ParseACL.NativeFieldInfoPtr_readers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseACL>.NativeClassPtr, "readers");
			ParseACL.NativeFieldInfoPtr_writers = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseACL>.NativeClassPtr, "writers");
			ParseACL.NativeMethodInfoPtr__ctor_Internal_Void_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL>.NativeClassPtr, 100663341);
			ParseACL.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL>.NativeClassPtr, 100663342);
			ParseACL.NativeMethodInfoPtr__ctor_Public_Void_ParseUser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL>.NativeClassPtr, 100663343);
			ParseACL.NativeMethodInfoPtr_Parse_Common_Internal_IJsonConvertible_ToJSON_Private_Virtual_Final_New_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL>.NativeClassPtr, 100663344);
			ParseACL.NativeMethodInfoPtr_SetAccess_Private_Void_AccessKind_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL>.NativeClassPtr, 100663345);
			ParseACL.NativeMethodInfoPtr_GetAccess_Private_Boolean_AccessKind_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL>.NativeClassPtr, 100663346);
			ParseACL.NativeMethodInfoPtr_get_PublicReadAccess_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL>.NativeClassPtr, 100663347);
			ParseACL.NativeMethodInfoPtr_set_PublicReadAccess_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL>.NativeClassPtr, 100663348);
			ParseACL.NativeMethodInfoPtr_get_PublicWriteAccess_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL>.NativeClassPtr, 100663349);
			ParseACL.NativeMethodInfoPtr_set_PublicWriteAccess_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL>.NativeClassPtr, 100663350);
			ParseACL.NativeMethodInfoPtr_SetReadAccess_Public_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL>.NativeClassPtr, 100663351);
			ParseACL.NativeMethodInfoPtr_SetReadAccess_Public_Void_ParseUser_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL>.NativeClassPtr, 100663352);
			ParseACL.NativeMethodInfoPtr_SetWriteAccess_Public_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL>.NativeClassPtr, 100663353);
			ParseACL.NativeMethodInfoPtr_SetWriteAccess_Public_Void_ParseUser_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL>.NativeClassPtr, 100663354);
			ParseACL.NativeMethodInfoPtr_GetReadAccess_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL>.NativeClassPtr, 100663355);
			ParseACL.NativeMethodInfoPtr_GetReadAccess_Public_Boolean_ParseUser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL>.NativeClassPtr, 100663356);
			ParseACL.NativeMethodInfoPtr_GetWriteAccess_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL>.NativeClassPtr, 100663357);
			ParseACL.NativeMethodInfoPtr_GetWriteAccess_Public_Boolean_ParseUser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL>.NativeClassPtr, 100663358);
			ParseACL.NativeMethodInfoPtr_SetRoleReadAccess_Public_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL>.NativeClassPtr, 100663359);
			ParseACL.NativeMethodInfoPtr_SetRoleReadAccess_Public_Void_ParseRole_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL>.NativeClassPtr, 100663360);
			ParseACL.NativeMethodInfoPtr_GetRoleReadAccess_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL>.NativeClassPtr, 100663361);
			ParseACL.NativeMethodInfoPtr_GetRoleReadAccess_Public_Boolean_ParseRole_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL>.NativeClassPtr, 100663362);
			ParseACL.NativeMethodInfoPtr_SetRoleWriteAccess_Public_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL>.NativeClassPtr, 100663363);
			ParseACL.NativeMethodInfoPtr_SetRoleWriteAccess_Public_Void_ParseRole_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL>.NativeClassPtr, 100663364);
			ParseACL.NativeMethodInfoPtr_GetRoleWriteAccess_Public_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL>.NativeClassPtr, 100663365);
			ParseACL.NativeMethodInfoPtr_GetRoleWriteAccess_Public_Boolean_ParseRole_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL>.NativeClassPtr, 100663366);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00002409 File Offset: 0x00000609
		public ParseACL(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00005504 File Offset: 0x00003704
		// (set) Token: 0x06000078 RID: 120 RVA: 0x00005524 File Offset: 0x00003724
		public unsafe static string publicName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseACL.NativeFieldInfoPtr_publicName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseACL.NativeFieldInfoPtr_publicName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000079 RID: 121 RVA: 0x0000553C File Offset: 0x0000373C
		// (set) Token: 0x0600007A RID: 122 RVA: 0x00005570 File Offset: 0x00003770
		public unsafe ICollection<string> readers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseACL.NativeFieldInfoPtr_readers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICollection<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseACL.NativeFieldInfoPtr_readers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600007B RID: 123 RVA: 0x00005598 File Offset: 0x00003798
		// (set) Token: 0x0600007C RID: 124 RVA: 0x000055CC File Offset: 0x000037CC
		public unsafe ICollection<string> writers
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseACL.NativeFieldInfoPtr_writers);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ICollection<string>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseACL.NativeFieldInfoPtr_writers), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400003B RID: 59
		private static readonly IntPtr NativeFieldInfoPtr_publicName;

		// Token: 0x0400003C RID: 60
		private static readonly IntPtr NativeFieldInfoPtr_readers;

		// Token: 0x0400003D RID: 61
		private static readonly IntPtr NativeFieldInfoPtr_writers;

		// Token: 0x0400003E RID: 62
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Internal_Void_IDictionary_2_String_Object_0;

		// Token: 0x0400003F RID: 63
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x04000040 RID: 64
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_ParseUser_0;

		// Token: 0x04000041 RID: 65
		private static readonly IntPtr NativeMethodInfoPtr_Parse_Common_Internal_IJsonConvertible_ToJSON_Private_Virtual_Final_New_IDictionary_2_String_Object_0;

		// Token: 0x04000042 RID: 66
		private static readonly IntPtr NativeMethodInfoPtr_SetAccess_Private_Void_AccessKind_String_Boolean_0;

		// Token: 0x04000043 RID: 67
		private static readonly IntPtr NativeMethodInfoPtr_GetAccess_Private_Boolean_AccessKind_String_0;

		// Token: 0x04000044 RID: 68
		private static readonly IntPtr NativeMethodInfoPtr_get_PublicReadAccess_Public_get_Boolean_0;

		// Token: 0x04000045 RID: 69
		private static readonly IntPtr NativeMethodInfoPtr_set_PublicReadAccess_Public_set_Void_Boolean_0;

		// Token: 0x04000046 RID: 70
		private static readonly IntPtr NativeMethodInfoPtr_get_PublicWriteAccess_Public_get_Boolean_0;

		// Token: 0x04000047 RID: 71
		private static readonly IntPtr NativeMethodInfoPtr_set_PublicWriteAccess_Public_set_Void_Boolean_0;

		// Token: 0x04000048 RID: 72
		private static readonly IntPtr NativeMethodInfoPtr_SetReadAccess_Public_Void_String_Boolean_0;

		// Token: 0x04000049 RID: 73
		private static readonly IntPtr NativeMethodInfoPtr_SetReadAccess_Public_Void_ParseUser_Boolean_0;

		// Token: 0x0400004A RID: 74
		private static readonly IntPtr NativeMethodInfoPtr_SetWriteAccess_Public_Void_String_Boolean_0;

		// Token: 0x0400004B RID: 75
		private static readonly IntPtr NativeMethodInfoPtr_SetWriteAccess_Public_Void_ParseUser_Boolean_0;

		// Token: 0x0400004C RID: 76
		private static readonly IntPtr NativeMethodInfoPtr_GetReadAccess_Public_Boolean_String_0;

		// Token: 0x0400004D RID: 77
		private static readonly IntPtr NativeMethodInfoPtr_GetReadAccess_Public_Boolean_ParseUser_0;

		// Token: 0x0400004E RID: 78
		private static readonly IntPtr NativeMethodInfoPtr_GetWriteAccess_Public_Boolean_String_0;

		// Token: 0x0400004F RID: 79
		private static readonly IntPtr NativeMethodInfoPtr_GetWriteAccess_Public_Boolean_ParseUser_0;

		// Token: 0x04000050 RID: 80
		private static readonly IntPtr NativeMethodInfoPtr_SetRoleReadAccess_Public_Void_String_Boolean_0;

		// Token: 0x04000051 RID: 81
		private static readonly IntPtr NativeMethodInfoPtr_SetRoleReadAccess_Public_Void_ParseRole_Boolean_0;

		// Token: 0x04000052 RID: 82
		private static readonly IntPtr NativeMethodInfoPtr_GetRoleReadAccess_Public_Boolean_String_0;

		// Token: 0x04000053 RID: 83
		private static readonly IntPtr NativeMethodInfoPtr_GetRoleReadAccess_Public_Boolean_ParseRole_0;

		// Token: 0x04000054 RID: 84
		private static readonly IntPtr NativeMethodInfoPtr_SetRoleWriteAccess_Public_Void_String_Boolean_0;

		// Token: 0x04000055 RID: 85
		private static readonly IntPtr NativeMethodInfoPtr_SetRoleWriteAccess_Public_Void_ParseRole_Boolean_0;

		// Token: 0x04000056 RID: 86
		private static readonly IntPtr NativeMethodInfoPtr_GetRoleWriteAccess_Public_Boolean_String_0;

		// Token: 0x04000057 RID: 87
		private static readonly IntPtr NativeMethodInfoPtr_GetRoleWriteAccess_Public_Boolean_ParseRole_0;

		// Token: 0x0200000C RID: 12
		public enum AccessKind
		{
			// Token: 0x04000059 RID: 89
			Read,
			// Token: 0x0400005A RID: 90
			Write
		}

		// Token: 0x0200000D RID: 13
		[ObfuscatedName("Parse.ParseACL/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique : Object
		{
			// Token: 0x0600007D RID: 125 RVA: 0x000055F4 File Offset: 0x000037F4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600007E RID: 126 RVA: 0x00005640 File Offset: 0x00003840
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008083, XrefRangeEnd = 1008096, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool __ctor_b__4_0(KeyValuePair<string, Object> pair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(pair);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique.NativeMethodInfoPtr___ctor_b__4_0_Internal_Boolean_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x0600007F RID: 127 RVA: 0x000056A8 File Offset: 0x000038A8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008096, XrefRangeEnd = 1008097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string __ctor_b__4_1(KeyValuePair<string, Object> pair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(pair);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique.NativeMethodInfoPtr___ctor_b__4_1_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000080 RID: 128 RVA: 0x0000570C File Offset: 0x0000390C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008097, XrefRangeEnd = 1008110, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe bool __ctor_b__4_2(KeyValuePair<string, Object> pair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(pair);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique.NativeMethodInfoPtr___ctor_b__4_2_Internal_Boolean_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x06000081 RID: 129 RVA: 0x00005774 File Offset: 0x00003974
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1008110, XrefRangeEnd = 1008111, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string __ctor_b__4_3(KeyValuePair<string, Object> pair)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(pair);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique.NativeMethodInfoPtr___ctor_b__4_3_Internal_String_KeyValuePair_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x06000082 RID: 130 RVA: 0x000057D8 File Offset: 0x000039D8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique()
			{
				Il2CppClassPointerStore<ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseACL>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique>.NativeClassPtr);
				ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique>.NativeClassPtr, "<>9");
				ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique.NativeFieldInfoPtr___9__4_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique>.NativeClassPtr, "<>9__4_0");
				ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique.NativeFieldInfoPtr___9__4_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique>.NativeClassPtr, "<>9__4_1");
				ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique.NativeFieldInfoPtr___9__4_2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique>.NativeClassPtr, "<>9__4_2");
				ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique.NativeFieldInfoPtr___9__4_3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique>.NativeClassPtr, "<>9__4_3");
				ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique>.NativeClassPtr, 100663368);
				ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique.NativeMethodInfoPtr___ctor_b__4_0_Internal_Boolean_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique>.NativeClassPtr, 100663369);
				ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique.NativeMethodInfoPtr___ctor_b__4_1_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique>.NativeClassPtr, 100663370);
				ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique.NativeMethodInfoPtr___ctor_b__4_2_Internal_Boolean_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique>.NativeClassPtr, 100663371);
				ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique.NativeMethodInfoPtr___ctor_b__4_3_Internal_String_KeyValuePair_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique>.NativeClassPtr, 100663372);
			}

			// Token: 0x06000083 RID: 131 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000022 RID: 34
			// (get) Token: 0x06000084 RID: 132 RVA: 0x000058CC File Offset: 0x00003ACC
			// (set) Token: 0x06000085 RID: 133 RVA: 0x000058F7 File Offset: 0x00003AF7
			public unsafe static ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000023 RID: 35
			// (get) Token: 0x06000086 RID: 134 RVA: 0x0000590C File Offset: 0x00003B0C
			// (set) Token: 0x06000087 RID: 135 RVA: 0x00005937 File Offset: 0x00003B37
			public unsafe static Func<KeyValuePair<string, Object>, bool> __9__4_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique.NativeFieldInfoPtr___9__4_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique.NativeFieldInfoPtr___9__4_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000024 RID: 36
			// (get) Token: 0x06000088 RID: 136 RVA: 0x0000594C File Offset: 0x00003B4C
			// (set) Token: 0x06000089 RID: 137 RVA: 0x00005977 File Offset: 0x00003B77
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__4_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique.NativeFieldInfoPtr___9__4_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique.NativeFieldInfoPtr___9__4_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000025 RID: 37
			// (get) Token: 0x0600008A RID: 138 RVA: 0x0000598C File Offset: 0x00003B8C
			// (set) Token: 0x0600008B RID: 139 RVA: 0x000059B7 File Offset: 0x00003BB7
			public unsafe static Func<KeyValuePair<string, Object>, bool> __9__4_2
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique.NativeFieldInfoPtr___9__4_2, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, bool>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique.NativeFieldInfoPtr___9__4_2, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000026 RID: 38
			// (get) Token: 0x0600008C RID: 140 RVA: 0x000059CC File Offset: 0x00003BCC
			// (set) Token: 0x0600008D RID: 141 RVA: 0x000059F7 File Offset: 0x00003BF7
			public unsafe static Func<KeyValuePair<string, Object>, string> __9__4_3
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique.NativeFieldInfoPtr___9__4_3, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<string, Object>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseACL.ObjectCompilerGeneratedNPrivateSealedObFu2KeSt2BoObFuKeUnique.NativeFieldInfoPtr___9__4_3, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400005B RID: 91
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400005C RID: 92
			private static readonly IntPtr NativeFieldInfoPtr___9__4_0;

			// Token: 0x0400005D RID: 93
			private static readonly IntPtr NativeFieldInfoPtr___9__4_1;

			// Token: 0x0400005E RID: 94
			private static readonly IntPtr NativeFieldInfoPtr___9__4_2;

			// Token: 0x0400005F RID: 95
			private static readonly IntPtr NativeFieldInfoPtr___9__4_3;

			// Token: 0x04000060 RID: 96
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000061 RID: 97
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__4_0_Internal_Boolean_KeyValuePair_2_String_Object_0;

			// Token: 0x04000062 RID: 98
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__4_1_Internal_String_KeyValuePair_2_String_Object_0;

			// Token: 0x04000063 RID: 99
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__4_2_Internal_Boolean_KeyValuePair_2_String_Object_0;

			// Token: 0x04000064 RID: 100
			private static readonly IntPtr NativeMethodInfoPtr___ctor_b__4_3_Internal_String_KeyValuePair_2_String_Object_0;
		}
	}
}
