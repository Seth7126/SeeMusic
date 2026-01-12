using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Threading;
using Il2CppSystem.Threading.Tasks;
using Parse.Core.Internal;

namespace Parse
{
	// Token: 0x020000A0 RID: 160
	public class ParseUser : ParseObject
	{
		// Token: 0x17000171 RID: 369
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x0001F3E4 File Offset: 0x0001D5E4
		public unsafe static IParseUserController UserController
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1017408, RefRangeEnd = 1017415, XrefRangeStart = 1017400, XrefRangeEnd = 1017408, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_get_UserController_Internal_Static_get_IParseUserController_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseUserController>(intPtr3) : null;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x0001F42C File Offset: 0x0001D62C
		public unsafe static IParseCurrentUserController CurrentUserController
		{
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 1017423, RefRangeEnd = 1017433, XrefRangeStart = 1017415, XrefRangeEnd = 1017423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_get_CurrentUserController_Internal_Static_get_IParseCurrentUserController_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseCurrentUserController>(intPtr3) : null;
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x0001F474 File Offset: 0x0001D674
		public unsafe bool IsAuthenticated
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017433, XrefRangeEnd = 1017453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_get_IsAuthenticated_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x0001F4C4 File Offset: 0x0001D6C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017453, XrefRangeEnd = 1017464, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void Remove(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseUser.NativeMethodInfoPtr_Remove_Public_Virtual_Void_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x0001F528 File Offset: 0x0001D728
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017464, XrefRangeEnd = 1017471, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsKeyMutable(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseUser.NativeMethodInfoPtr_IsKeyMutable_Protected_Virtual_Boolean_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x0001F59C File Offset: 0x0001D79C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017471, XrefRangeEnd = 1017491, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void HandleSave(IObjectState serverState)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(serverState);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseUser.NativeMethodInfoPtr_HandleSave_Internal_Virtual_Void_IObjectState_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x0001F600 File Offset: 0x0001D800
		public unsafe string SessionToken
		{
			[CallerCount(8)]
			[CachedScanResults(RefRangeStart = 1017501, RefRangeEnd = 1017509, XrefRangeStart = 1017491, XrefRangeEnd = 1017501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_get_SessionToken_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000592 RID: 1426 RVA: 0x0001F64C File Offset: 0x0001D84C
		public unsafe static string CurrentSessionToken
		{
			[CallerCount(10)]
			[CachedScanResults(RefRangeStart = 1017524, RefRangeEnd = 1017534, XrefRangeStart = 1017509, XrefRangeEnd = 1017524, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_get_CurrentSessionToken_Internal_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x0001F688 File Offset: 0x0001D888
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017534, XrefRangeEnd = 1017542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<string> GetCurrentSessionTokenAsync(CancellationToken cancellationToken = null)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_GetCurrentSessionTokenAsync_Internal_Static_Task_1_String_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
			}
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x0001F6EC File Offset: 0x0001D8EC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017542, XrefRangeEnd = 1017563, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task SetSessionTokenAsync(string newSessionToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(newSessionToken);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_SetSessionTokenAsync_Internal_Task_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x0001F75C File Offset: 0x0001D95C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017563, XrefRangeEnd = 1017580, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task SetSessionTokenAsync(string newSessionToken, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(newSessionToken);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_SetSessionTokenAsync_Internal_Task_String_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x0001F7E8 File Offset: 0x0001D9E8
		// (set) Token: 0x06000597 RID: 1431 RVA: 0x0001F834 File Offset: 0x0001DA34
		public unsafe string Username
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017580, XrefRangeEnd = 1017585, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_get_Username_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017585, XrefRangeEnd = 1017590, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_set_Username_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000598 RID: 1432 RVA: 0x0001F890 File Offset: 0x0001DA90
		// (set) Token: 0x06000599 RID: 1433 RVA: 0x0001F8DC File Offset: 0x0001DADC
		public unsafe string Password
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017590, XrefRangeEnd = 1017595, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_get_Password_Private_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017595, XrefRangeEnd = 1017600, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_set_Password_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600059A RID: 1434 RVA: 0x0001F938 File Offset: 0x0001DB38
		// (set) Token: 0x0600059B RID: 1435 RVA: 0x0001F984 File Offset: 0x0001DB84
		public unsafe string Email
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017600, XrefRangeEnd = 1017605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_get_Email_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017605, XrefRangeEnd = 1017610, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_set_Email_Public_set_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x0001F9E0 File Offset: 0x0001DBE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1017680, RefRangeEnd = 1017681, XrefRangeStart = 1017610, XrefRangeEnd = 1017680, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task SignUpAsync(Task toAwait, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_SignUpAsync_Internal_Task_Task_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x0001FA6C File Offset: 0x0001DC6C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017681, XrefRangeEnd = 1017701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task SignUpAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_SignUpAsync_Public_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x0001FAC4 File Offset: 0x0001DCC4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017701, XrefRangeEnd = 1017717, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task SignUpAsync(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_SignUpAsync_Public_Task_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x0001FB38 File Offset: 0x0001DD38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017717, XrefRangeEnd = 1017725, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<ParseUser> LogInAsync(string username, string password)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(username);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(password);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_LogInAsync_Public_Static_Task_1_ParseUser_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseUser>>(intPtr3) : null;
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x0001FBB0 File Offset: 0x0001DDB0
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1017755, RefRangeEnd = 1017757, XrefRangeStart = 1017725, XrefRangeEnd = 1017755, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<ParseUser> LogInAsync(string username, string password, CancellationToken cancellationToken)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(username);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(password);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_LogInAsync_Public_Static_Task_1_ParseUser_String_String_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseUser>>(intPtr3) : null;
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x0001FC44 File Offset: 0x0001DE44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017757, XrefRangeEnd = 1017793, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<ParseUser> BecomeAsync(string sessionToken)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_BecomeAsync_Public_Static_Task_1_ParseUser_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseUser>>(intPtr3) : null;
			}
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x0001FCA4 File Offset: 0x0001DEA4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017793, XrefRangeEnd = 1017822, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<ParseUser> BecomeAsync(string sessionToken, CancellationToken cancellationToken)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_BecomeAsync_Public_Static_Task_1_ParseUser_String_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseUser>>(intPtr3) : null;
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x0001FD20 File Offset: 0x0001DF20
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017822, XrefRangeEnd = 1017840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task SaveAsync(Task toAwait, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseUser.NativeMethodInfoPtr_SaveAsync_Protected_Virtual_Task_Task_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x0001FDB8 File Offset: 0x0001DFB8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017840, XrefRangeEnd = 1017880, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override Task<ParseObject> FetchAsyncInternal(Task toAwait, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseUser.NativeMethodInfoPtr_FetchAsyncInternal_Internal_Virtual_Task_1_ParseObject_Task_CancellationToken_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseObject>>(intPtr3) : null;
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x0001FE50 File Offset: 0x0001E050
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1017911, RefRangeEnd = 1017913, XrefRangeStart = 1017880, XrefRangeEnd = 1017911, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LogOut()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_LogOut_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x0001FE84 File Offset: 0x0001E084
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017913, XrefRangeEnd = 1017940, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task LogOutAsync()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_LogOutAsync_Public_Static_Task_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x0001FECC File Offset: 0x0001E0CC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017940, XrefRangeEnd = 1017960, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task LogOutAsync(CancellationToken cancellationToken)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_LogOutAsync_Public_Static_Task_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x0001FF30 File Offset: 0x0001E130
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1018030, RefRangeEnd = 1018031, XrefRangeStart = 1017960, XrefRangeEnd = 1018030, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task LogOutAsync(Task toAwait, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_LogOutAsync_Internal_Task_Task_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x0001FFBC File Offset: 0x0001E1BC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1018059, RefRangeEnd = 1018060, XrefRangeStart = 1018031, XrefRangeEnd = 1018059, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void LogOutWithProviders()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_LogOutWithProviders_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x060005AA RID: 1450 RVA: 0x0001FFF0 File Offset: 0x0001E1F0
		public unsafe static ParseUser CurrentUser
		{
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 1018069, RefRangeEnd = 1018124, XrefRangeStart = 1018060, XrefRangeEnd = 1018069, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_get_CurrentUser_Public_Static_get_ParseUser_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseUser>(intPtr3) : null;
			}
		}

		// Token: 0x060005AB RID: 1451 RVA: 0x00020038 File Offset: 0x0001E238
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1018132, RefRangeEnd = 1018138, XrefRangeStart = 1018124, XrefRangeEnd = 1018132, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<ParseUser> GetCurrentUserAsync()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_GetCurrentUserAsync_Internal_Static_Task_1_ParseUser_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseUser>>(intPtr3) : null;
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x00020080 File Offset: 0x0001E280
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1018147, RefRangeEnd = 1018149, XrefRangeStart = 1018138, XrefRangeEnd = 1018147, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<ParseUser> GetCurrentUserAsync(CancellationToken cancellationToken)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_GetCurrentUserAsync_Internal_Static_Task_1_ParseUser_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseUser>>(intPtr3) : null;
			}
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x000200E4 File Offset: 0x0001E2E4
		[CallerCount(8)]
		[CachedScanResults(RefRangeStart = 1018165, RefRangeEnd = 1018173, XrefRangeStart = 1018149, XrefRangeEnd = 1018165, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task SaveCurrentUserAsync(ParseUser user)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(user);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_SaveCurrentUserAsync_Private_Static_Task_ParseUser_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x00020144 File Offset: 0x0001E344
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1018173, XrefRangeEnd = 1018182, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task SaveCurrentUserAsync(ParseUser user, CancellationToken cancellationToken)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(user);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_SaveCurrentUserAsync_Private_Static_Task_ParseUser_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x000201C0 File Offset: 0x0001E3C0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1018182, XrefRangeEnd = 1018190, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ClearInMemoryUser()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_ClearInMemoryUser_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x060005B0 RID: 1456 RVA: 0x000201F4 File Offset: 0x0001E3F4
		public unsafe static ParseQuery<ParseUser> Query
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1018190, XrefRangeEnd = 1018196, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_get_Query_Public_Static_get_ParseQuery_1_ParseUser_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<ParseUser>>(intPtr3) : null;
			}
		}

		// Token: 0x060005B1 RID: 1457 RVA: 0x0002023C File Offset: 0x0001E43C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1018196, XrefRangeEnd = 1018204, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task EnableRevocableSessionAsync()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_EnableRevocableSessionAsync_Public_Static_Task_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x00020284 File Offset: 0x0001E484
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1018232, RefRangeEnd = 1018233, XrefRangeStart = 1018204, XrefRangeEnd = 1018232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task EnableRevocableSessionAsync(CancellationToken cancellationToken)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_EnableRevocableSessionAsync_Public_Static_Task_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x000202E8 File Offset: 0x0001E4E8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1018233, XrefRangeEnd = 1018244, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DisableRevocableSession()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_DisableRevocableSession_Internal_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x060005B4 RID: 1460 RVA: 0x0002031C File Offset: 0x0001E51C
		public unsafe static bool IsRevocableSessionEnabled
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1018255, RefRangeEnd = 1018256, XrefRangeStart = 1018244, XrefRangeEnd = 1018255, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_get_IsRevocableSessionEnabled_Internal_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x00020360 File Offset: 0x0001E560
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1018256, XrefRangeEnd = 1018261, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task UpgradeToRevocableSessionAsync()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_UpgradeToRevocableSessionAsync_Internal_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x000203B8 File Offset: 0x0001E5B8
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1018277, RefRangeEnd = 1018279, XrefRangeStart = 1018261, XrefRangeEnd = 1018277, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task UpgradeToRevocableSessionAsync(CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_UpgradeToRevocableSessionAsync_Internal_Task_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x060005B7 RID: 1463 RVA: 0x0002042C File Offset: 0x0001E62C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1018279, XrefRangeEnd = 1018346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task UpgradeToRevocableSessionAsync(Task toAwait, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_UpgradeToRevocableSessionAsync_Internal_Task_Task_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x000204B8 File Offset: 0x0001E6B8
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1018360, RefRangeEnd = 1018366, XrefRangeStart = 1018346, XrefRangeEnd = 1018360, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task RequestPasswordResetAsync(string email)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(email);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_RequestPasswordResetAsync_Public_Static_Task_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x00020518 File Offset: 0x0001E718
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1018366, XrefRangeEnd = 1018373, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task RequestPasswordResetAsync(string email, CancellationToken cancellationToken)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(email);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_RequestPasswordResetAsync_Public_Static_Task_String_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x060005BA RID: 1466 RVA: 0x00020594 File Offset: 0x0001E794
		// (set) Token: 0x060005BB RID: 1467 RVA: 0x000205EC File Offset: 0x0001E7EC
		public unsafe IDictionary<string, IDictionary<string, Object>> AuthData
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 1018378, RefRangeEnd = 1018381, XrefRangeStart = 1018373, XrefRangeEnd = 1018378, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_get_AuthData_Internal_get_IDictionary_2_String_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IDictionary<string, IDictionary<string, Object>>>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1018381, XrefRangeEnd = 1018383, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_set_AuthData_Private_set_Void_IDictionary_2_String_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x00020648 File Offset: 0x0001E848
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1018390, RefRangeEnd = 1018393, XrefRangeStart = 1018383, XrefRangeEnd = 1018390, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static IParseAuthenticationProvider GetProvider(string providerName)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(providerName);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_GetProvider_Private_Static_IParseAuthenticationProvider_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseAuthenticationProvider>(intPtr3) : null;
			}
		}

		// Token: 0x060005BD RID: 1469 RVA: 0x000206A8 File Offset: 0x0001E8A8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1018433, RefRangeEnd = 1018434, XrefRangeStart = 1018393, XrefRangeEnd = 1018433, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void CleanupAuthData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_CleanupAuthData_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x000206EC File Offset: 0x0001E8EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1018467, RefRangeEnd = 1018469, XrefRangeStart = 1018434, XrefRangeEnd = 1018467, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SynchronizeAllAuthData()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_SynchronizeAllAuthData_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x00020730 File Offset: 0x0001E930
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1018497, RefRangeEnd = 1018499, XrefRangeStart = 1018469, XrefRangeEnd = 1018497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SynchronizeAuthData(IParseAuthenticationProvider provider)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_SynchronizeAuthData_Private_Void_IParseAuthenticationProvider_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x0002078C File Offset: 0x0001E98C
		[CallerCount(3)]
		[CachedScanResults(RefRangeStart = 1018517, RefRangeEnd = 1018520, XrefRangeStart = 1018499, XrefRangeEnd = 1018517, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task LinkWithAsync(string authType, IDictionary<string, Object> data, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(authType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_LinkWithAsync_Internal_Task_String_IDictionary_2_String_Object_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x00020830 File Offset: 0x0001EA30
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1018520, XrefRangeEnd = 1018545, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task LinkWithAsync(string authType, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(authType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_LinkWithAsync_Internal_Task_String_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x000208BC File Offset: 0x0001EABC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1018545, XrefRangeEnd = 1018546, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task UnlinkFromAsync(string authType, CancellationToken cancellationToken)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(authType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_UnlinkFromAsync_Internal_Task_String_CancellationToken_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x00020948 File Offset: 0x0001EB48
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1018546, XrefRangeEnd = 1018562, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe bool IsLinked(string authType)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(authType);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_IsLinked_Internal_Boolean_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x000209B0 File Offset: 0x0001EBB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1018597, RefRangeEnd = 1018598, XrefRangeStart = 1018562, XrefRangeEnd = 1018597, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<ParseUser> LogInWithAsync(string authType, IDictionary<string, Object> data, CancellationToken cancellationToken)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(authType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(data);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_LogInWithAsync_Internal_Static_Task_1_ParseUser_String_IDictionary_2_String_Object_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseUser>>(intPtr3) : null;
		}

		// Token: 0x060005C5 RID: 1477 RVA: 0x00020A44 File Offset: 0x0001EC44
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1018598, XrefRangeEnd = 1018624, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<ParseUser> LogInWithAsync(string authType, CancellationToken cancellationToken)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(authType);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_LogInWithAsync_Internal_Static_Task_1_ParseUser_String_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseUser>>(intPtr3) : null;
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x00020AC0 File Offset: 0x0001ECC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1018624, XrefRangeEnd = 1018636, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void RegisterProvider(IParseAuthenticationProvider provider)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(provider);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr_RegisterProvider_Internal_Static_Void_IParseAuthenticationProvider_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x00020B0C File Offset: 0x0001ED0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1018636, XrefRangeEnd = 1018644, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseUser()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseUser>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x00020B58 File Offset: 0x0001ED58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1018644, XrefRangeEnd = 1018661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task _SaveAsync_b__34_0(Task _)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr__SaveAsync_b__34_0_Private_Task_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
			}
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x00020BC8 File Offset: 0x0001EDC8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1018661, XrefRangeEnd = 1018685, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Task<ParseObject> _FetchAsyncInternal_b__35_0(Task<ParseObject> t)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.NativeMethodInfoPtr__FetchAsyncInternal_b__35_0_Private_Task_1_ParseObject_Task_1_ParseObject_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseObject>>(intPtr3) : null;
			}
		}

		// Token: 0x060005CA RID: 1482 RVA: 0x00020C38 File Offset: 0x0001EE38
		// Note: this type is marked as 'beforefieldinit'.
		static ParseUser()
		{
			Il2CppClassPointerStore<ParseUser>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse", "ParseUser");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseUser>.NativeClassPtr);
			ParseUser.NativeFieldInfoPtr_authProviders = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, "authProviders");
			ParseUser.NativeFieldInfoPtr_readOnlyKeys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, "readOnlyKeys");
			ParseUser.NativeFieldInfoPtr_isRevocableSessionEnabledMutex = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, "isRevocableSessionEnabledMutex");
			ParseUser.NativeFieldInfoPtr_isRevocableSessionEnabled = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, "isRevocableSessionEnabled");
			ParseUser.NativeMethodInfoPtr_get_UserController_Internal_Static_get_IParseUserController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100663992);
			ParseUser.NativeMethodInfoPtr_get_CurrentUserController_Internal_Static_get_IParseCurrentUserController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100663993);
			ParseUser.NativeMethodInfoPtr_get_IsAuthenticated_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100663994);
			ParseUser.NativeMethodInfoPtr_Remove_Public_Virtual_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100663995);
			ParseUser.NativeMethodInfoPtr_IsKeyMutable_Protected_Virtual_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100663996);
			ParseUser.NativeMethodInfoPtr_HandleSave_Internal_Virtual_Void_IObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100663997);
			ParseUser.NativeMethodInfoPtr_get_SessionToken_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100663998);
			ParseUser.NativeMethodInfoPtr_get_CurrentSessionToken_Internal_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100663999);
			ParseUser.NativeMethodInfoPtr_GetCurrentSessionTokenAsync_Internal_Static_Task_1_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664000);
			ParseUser.NativeMethodInfoPtr_SetSessionTokenAsync_Internal_Task_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664001);
			ParseUser.NativeMethodInfoPtr_SetSessionTokenAsync_Internal_Task_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664002);
			ParseUser.NativeMethodInfoPtr_get_Username_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664003);
			ParseUser.NativeMethodInfoPtr_set_Username_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664004);
			ParseUser.NativeMethodInfoPtr_get_Password_Private_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664005);
			ParseUser.NativeMethodInfoPtr_set_Password_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664006);
			ParseUser.NativeMethodInfoPtr_get_Email_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664007);
			ParseUser.NativeMethodInfoPtr_set_Email_Public_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664008);
			ParseUser.NativeMethodInfoPtr_SignUpAsync_Internal_Task_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664009);
			ParseUser.NativeMethodInfoPtr_SignUpAsync_Public_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664010);
			ParseUser.NativeMethodInfoPtr_SignUpAsync_Public_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664011);
			ParseUser.NativeMethodInfoPtr_LogInAsync_Public_Static_Task_1_ParseUser_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664012);
			ParseUser.NativeMethodInfoPtr_LogInAsync_Public_Static_Task_1_ParseUser_String_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664013);
			ParseUser.NativeMethodInfoPtr_BecomeAsync_Public_Static_Task_1_ParseUser_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664014);
			ParseUser.NativeMethodInfoPtr_BecomeAsync_Public_Static_Task_1_ParseUser_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664015);
			ParseUser.NativeMethodInfoPtr_SaveAsync_Protected_Virtual_Task_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664016);
			ParseUser.NativeMethodInfoPtr_FetchAsyncInternal_Internal_Virtual_Task_1_ParseObject_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664017);
			ParseUser.NativeMethodInfoPtr_LogOut_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664018);
			ParseUser.NativeMethodInfoPtr_LogOutAsync_Public_Static_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664019);
			ParseUser.NativeMethodInfoPtr_LogOutAsync_Public_Static_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664020);
			ParseUser.NativeMethodInfoPtr_LogOutAsync_Internal_Task_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664021);
			ParseUser.NativeMethodInfoPtr_LogOutWithProviders_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664022);
			ParseUser.NativeMethodInfoPtr_get_CurrentUser_Public_Static_get_ParseUser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664023);
			ParseUser.NativeMethodInfoPtr_GetCurrentUserAsync_Internal_Static_Task_1_ParseUser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664024);
			ParseUser.NativeMethodInfoPtr_GetCurrentUserAsync_Internal_Static_Task_1_ParseUser_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664025);
			ParseUser.NativeMethodInfoPtr_SaveCurrentUserAsync_Private_Static_Task_ParseUser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664026);
			ParseUser.NativeMethodInfoPtr_SaveCurrentUserAsync_Private_Static_Task_ParseUser_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664027);
			ParseUser.NativeMethodInfoPtr_ClearInMemoryUser_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664028);
			ParseUser.NativeMethodInfoPtr_get_Query_Public_Static_get_ParseQuery_1_ParseUser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664029);
			ParseUser.NativeMethodInfoPtr_EnableRevocableSessionAsync_Public_Static_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664030);
			ParseUser.NativeMethodInfoPtr_EnableRevocableSessionAsync_Public_Static_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664031);
			ParseUser.NativeMethodInfoPtr_DisableRevocableSession_Internal_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664032);
			ParseUser.NativeMethodInfoPtr_get_IsRevocableSessionEnabled_Internal_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664033);
			ParseUser.NativeMethodInfoPtr_UpgradeToRevocableSessionAsync_Internal_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664034);
			ParseUser.NativeMethodInfoPtr_UpgradeToRevocableSessionAsync_Internal_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664035);
			ParseUser.NativeMethodInfoPtr_UpgradeToRevocableSessionAsync_Internal_Task_Task_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664036);
			ParseUser.NativeMethodInfoPtr_RequestPasswordResetAsync_Public_Static_Task_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664037);
			ParseUser.NativeMethodInfoPtr_RequestPasswordResetAsync_Public_Static_Task_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664038);
			ParseUser.NativeMethodInfoPtr_get_AuthData_Internal_get_IDictionary_2_String_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664039);
			ParseUser.NativeMethodInfoPtr_set_AuthData_Private_set_Void_IDictionary_2_String_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664040);
			ParseUser.NativeMethodInfoPtr_GetProvider_Private_Static_IParseAuthenticationProvider_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664041);
			ParseUser.NativeMethodInfoPtr_CleanupAuthData_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664042);
			ParseUser.NativeMethodInfoPtr_SynchronizeAllAuthData_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664043);
			ParseUser.NativeMethodInfoPtr_SynchronizeAuthData_Private_Void_IParseAuthenticationProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664044);
			ParseUser.NativeMethodInfoPtr_LinkWithAsync_Internal_Task_String_IDictionary_2_String_Object_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664045);
			ParseUser.NativeMethodInfoPtr_LinkWithAsync_Internal_Task_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664046);
			ParseUser.NativeMethodInfoPtr_UnlinkFromAsync_Internal_Task_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664047);
			ParseUser.NativeMethodInfoPtr_IsLinked_Internal_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664048);
			ParseUser.NativeMethodInfoPtr_LogInWithAsync_Internal_Static_Task_1_ParseUser_String_IDictionary_2_String_Object_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664049);
			ParseUser.NativeMethodInfoPtr_LogInWithAsync_Internal_Static_Task_1_ParseUser_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664050);
			ParseUser.NativeMethodInfoPtr_RegisterProvider_Internal_Static_Void_IParseAuthenticationProvider_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664051);
			ParseUser.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664052);
			ParseUser.NativeMethodInfoPtr__SaveAsync_b__34_0_Private_Task_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664054);
			ParseUser.NativeMethodInfoPtr__FetchAsyncInternal_b__35_0_Private_Task_1_ParseObject_Task_1_ParseObject_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, 100664055);
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x0000C4AC File Offset: 0x0000A6AC
		public ParseUser(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x000211A4 File Offset: 0x0001F3A4
		// (set) Token: 0x060005CD RID: 1485 RVA: 0x000211CF File Offset: 0x0001F3CF
		public unsafe static IDictionary<string, IParseAuthenticationProvider> authProviders
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseUser.NativeFieldInfoPtr_authProviders, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, IParseAuthenticationProvider>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseUser.NativeFieldInfoPtr_authProviders, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x000211E4 File Offset: 0x0001F3E4
		// (set) Token: 0x060005CF RID: 1487 RVA: 0x0002120F File Offset: 0x0001F40F
		public unsafe static HashSet<string> readOnlyKeys
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseUser.NativeFieldInfoPtr_readOnlyKeys, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseUser.NativeFieldInfoPtr_readOnlyKeys, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x060005D0 RID: 1488 RVA: 0x00021224 File Offset: 0x0001F424
		// (set) Token: 0x060005D1 RID: 1489 RVA: 0x0002124F File Offset: 0x0001F44F
		public unsafe static Object isRevocableSessionEnabledMutex
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseUser.NativeFieldInfoPtr_isRevocableSessionEnabledMutex, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseUser.NativeFieldInfoPtr_isRevocableSessionEnabledMutex, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060005D2 RID: 1490 RVA: 0x00021264 File Offset: 0x0001F464
		// (set) Token: 0x060005D3 RID: 1491 RVA: 0x00021282 File Offset: 0x0001F482
		public unsafe static bool isRevocableSessionEnabled
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(ParseUser.NativeFieldInfoPtr_isRevocableSessionEnabled, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseUser.NativeFieldInfoPtr_isRevocableSessionEnabled, (void*)(&value));
			}
		}

		// Token: 0x04000409 RID: 1033
		private static readonly IntPtr NativeFieldInfoPtr_authProviders;

		// Token: 0x0400040A RID: 1034
		private static readonly IntPtr NativeFieldInfoPtr_readOnlyKeys;

		// Token: 0x0400040B RID: 1035
		private static readonly IntPtr NativeFieldInfoPtr_isRevocableSessionEnabledMutex;

		// Token: 0x0400040C RID: 1036
		private static readonly IntPtr NativeFieldInfoPtr_isRevocableSessionEnabled;

		// Token: 0x0400040D RID: 1037
		private static readonly IntPtr NativeMethodInfoPtr_get_UserController_Internal_Static_get_IParseUserController_0;

		// Token: 0x0400040E RID: 1038
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentUserController_Internal_Static_get_IParseCurrentUserController_0;

		// Token: 0x0400040F RID: 1039
		private static readonly IntPtr NativeMethodInfoPtr_get_IsAuthenticated_Public_get_Boolean_0;

		// Token: 0x04000410 RID: 1040
		private static readonly IntPtr NativeMethodInfoPtr_Remove_Public_Virtual_Void_String_0;

		// Token: 0x04000411 RID: 1041
		private static readonly IntPtr NativeMethodInfoPtr_IsKeyMutable_Protected_Virtual_Boolean_String_0;

		// Token: 0x04000412 RID: 1042
		private static readonly IntPtr NativeMethodInfoPtr_HandleSave_Internal_Virtual_Void_IObjectState_0;

		// Token: 0x04000413 RID: 1043
		private static readonly IntPtr NativeMethodInfoPtr_get_SessionToken_Public_get_String_0;

		// Token: 0x04000414 RID: 1044
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentSessionToken_Internal_Static_get_String_0;

		// Token: 0x04000415 RID: 1045
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentSessionTokenAsync_Internal_Static_Task_1_String_CancellationToken_0;

		// Token: 0x04000416 RID: 1046
		private static readonly IntPtr NativeMethodInfoPtr_SetSessionTokenAsync_Internal_Task_String_0;

		// Token: 0x04000417 RID: 1047
		private static readonly IntPtr NativeMethodInfoPtr_SetSessionTokenAsync_Internal_Task_String_CancellationToken_0;

		// Token: 0x04000418 RID: 1048
		private static readonly IntPtr NativeMethodInfoPtr_get_Username_Public_get_String_0;

		// Token: 0x04000419 RID: 1049
		private static readonly IntPtr NativeMethodInfoPtr_set_Username_Public_set_Void_String_0;

		// Token: 0x0400041A RID: 1050
		private static readonly IntPtr NativeMethodInfoPtr_get_Password_Private_get_String_0;

		// Token: 0x0400041B RID: 1051
		private static readonly IntPtr NativeMethodInfoPtr_set_Password_Public_set_Void_String_0;

		// Token: 0x0400041C RID: 1052
		private static readonly IntPtr NativeMethodInfoPtr_get_Email_Public_get_String_0;

		// Token: 0x0400041D RID: 1053
		private static readonly IntPtr NativeMethodInfoPtr_set_Email_Public_set_Void_String_0;

		// Token: 0x0400041E RID: 1054
		private static readonly IntPtr NativeMethodInfoPtr_SignUpAsync_Internal_Task_Task_CancellationToken_0;

		// Token: 0x0400041F RID: 1055
		private static readonly IntPtr NativeMethodInfoPtr_SignUpAsync_Public_Task_0;

		// Token: 0x04000420 RID: 1056
		private static readonly IntPtr NativeMethodInfoPtr_SignUpAsync_Public_Task_CancellationToken_0;

		// Token: 0x04000421 RID: 1057
		private static readonly IntPtr NativeMethodInfoPtr_LogInAsync_Public_Static_Task_1_ParseUser_String_String_0;

		// Token: 0x04000422 RID: 1058
		private static readonly IntPtr NativeMethodInfoPtr_LogInAsync_Public_Static_Task_1_ParseUser_String_String_CancellationToken_0;

		// Token: 0x04000423 RID: 1059
		private static readonly IntPtr NativeMethodInfoPtr_BecomeAsync_Public_Static_Task_1_ParseUser_String_0;

		// Token: 0x04000424 RID: 1060
		private static readonly IntPtr NativeMethodInfoPtr_BecomeAsync_Public_Static_Task_1_ParseUser_String_CancellationToken_0;

		// Token: 0x04000425 RID: 1061
		private static readonly IntPtr NativeMethodInfoPtr_SaveAsync_Protected_Virtual_Task_Task_CancellationToken_0;

		// Token: 0x04000426 RID: 1062
		private static readonly IntPtr NativeMethodInfoPtr_FetchAsyncInternal_Internal_Virtual_Task_1_ParseObject_Task_CancellationToken_0;

		// Token: 0x04000427 RID: 1063
		private static readonly IntPtr NativeMethodInfoPtr_LogOut_Public_Static_Void_0;

		// Token: 0x04000428 RID: 1064
		private static readonly IntPtr NativeMethodInfoPtr_LogOutAsync_Public_Static_Task_0;

		// Token: 0x04000429 RID: 1065
		private static readonly IntPtr NativeMethodInfoPtr_LogOutAsync_Public_Static_Task_CancellationToken_0;

		// Token: 0x0400042A RID: 1066
		private static readonly IntPtr NativeMethodInfoPtr_LogOutAsync_Internal_Task_Task_CancellationToken_0;

		// Token: 0x0400042B RID: 1067
		private static readonly IntPtr NativeMethodInfoPtr_LogOutWithProviders_Private_Static_Void_0;

		// Token: 0x0400042C RID: 1068
		private static readonly IntPtr NativeMethodInfoPtr_get_CurrentUser_Public_Static_get_ParseUser_0;

		// Token: 0x0400042D RID: 1069
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentUserAsync_Internal_Static_Task_1_ParseUser_0;

		// Token: 0x0400042E RID: 1070
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentUserAsync_Internal_Static_Task_1_ParseUser_CancellationToken_0;

		// Token: 0x0400042F RID: 1071
		private static readonly IntPtr NativeMethodInfoPtr_SaveCurrentUserAsync_Private_Static_Task_ParseUser_0;

		// Token: 0x04000430 RID: 1072
		private static readonly IntPtr NativeMethodInfoPtr_SaveCurrentUserAsync_Private_Static_Task_ParseUser_CancellationToken_0;

		// Token: 0x04000431 RID: 1073
		private static readonly IntPtr NativeMethodInfoPtr_ClearInMemoryUser_Internal_Static_Void_0;

		// Token: 0x04000432 RID: 1074
		private static readonly IntPtr NativeMethodInfoPtr_get_Query_Public_Static_get_ParseQuery_1_ParseUser_0;

		// Token: 0x04000433 RID: 1075
		private static readonly IntPtr NativeMethodInfoPtr_EnableRevocableSessionAsync_Public_Static_Task_0;

		// Token: 0x04000434 RID: 1076
		private static readonly IntPtr NativeMethodInfoPtr_EnableRevocableSessionAsync_Public_Static_Task_CancellationToken_0;

		// Token: 0x04000435 RID: 1077
		private static readonly IntPtr NativeMethodInfoPtr_DisableRevocableSession_Internal_Static_Void_0;

		// Token: 0x04000436 RID: 1078
		private static readonly IntPtr NativeMethodInfoPtr_get_IsRevocableSessionEnabled_Internal_Static_get_Boolean_0;

		// Token: 0x04000437 RID: 1079
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeToRevocableSessionAsync_Internal_Task_0;

		// Token: 0x04000438 RID: 1080
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeToRevocableSessionAsync_Internal_Task_CancellationToken_0;

		// Token: 0x04000439 RID: 1081
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeToRevocableSessionAsync_Internal_Task_Task_CancellationToken_0;

		// Token: 0x0400043A RID: 1082
		private static readonly IntPtr NativeMethodInfoPtr_RequestPasswordResetAsync_Public_Static_Task_String_0;

		// Token: 0x0400043B RID: 1083
		private static readonly IntPtr NativeMethodInfoPtr_RequestPasswordResetAsync_Public_Static_Task_String_CancellationToken_0;

		// Token: 0x0400043C RID: 1084
		private static readonly IntPtr NativeMethodInfoPtr_get_AuthData_Internal_get_IDictionary_2_String_IDictionary_2_String_Object_0;

		// Token: 0x0400043D RID: 1085
		private static readonly IntPtr NativeMethodInfoPtr_set_AuthData_Private_set_Void_IDictionary_2_String_IDictionary_2_String_Object_0;

		// Token: 0x0400043E RID: 1086
		private static readonly IntPtr NativeMethodInfoPtr_GetProvider_Private_Static_IParseAuthenticationProvider_String_0;

		// Token: 0x0400043F RID: 1087
		private static readonly IntPtr NativeMethodInfoPtr_CleanupAuthData_Private_Void_0;

		// Token: 0x04000440 RID: 1088
		private static readonly IntPtr NativeMethodInfoPtr_SynchronizeAllAuthData_Private_Void_0;

		// Token: 0x04000441 RID: 1089
		private static readonly IntPtr NativeMethodInfoPtr_SynchronizeAuthData_Private_Void_IParseAuthenticationProvider_0;

		// Token: 0x04000442 RID: 1090
		private static readonly IntPtr NativeMethodInfoPtr_LinkWithAsync_Internal_Task_String_IDictionary_2_String_Object_CancellationToken_0;

		// Token: 0x04000443 RID: 1091
		private static readonly IntPtr NativeMethodInfoPtr_LinkWithAsync_Internal_Task_String_CancellationToken_0;

		// Token: 0x04000444 RID: 1092
		private static readonly IntPtr NativeMethodInfoPtr_UnlinkFromAsync_Internal_Task_String_CancellationToken_0;

		// Token: 0x04000445 RID: 1093
		private static readonly IntPtr NativeMethodInfoPtr_IsLinked_Internal_Boolean_String_0;

		// Token: 0x04000446 RID: 1094
		private static readonly IntPtr NativeMethodInfoPtr_LogInWithAsync_Internal_Static_Task_1_ParseUser_String_IDictionary_2_String_Object_CancellationToken_0;

		// Token: 0x04000447 RID: 1095
		private static readonly IntPtr NativeMethodInfoPtr_LogInWithAsync_Internal_Static_Task_1_ParseUser_String_CancellationToken_0;

		// Token: 0x04000448 RID: 1096
		private static readonly IntPtr NativeMethodInfoPtr_RegisterProvider_Internal_Static_Void_IParseAuthenticationProvider_0;

		// Token: 0x04000449 RID: 1097
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0400044A RID: 1098
		private static readonly IntPtr NativeMethodInfoPtr__SaveAsync_b__34_0_Private_Task_Task_0;

		// Token: 0x0400044B RID: 1099
		private static readonly IntPtr NativeMethodInfoPtr__FetchAsyncInternal_b__35_0_Private_Task_1_ParseObject_Task_1_ParseObject_0;

		// Token: 0x020000A1 RID: 161
		[ObfuscatedName("Parse.ParseUser/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique : Object
		{
			// Token: 0x060005D4 RID: 1492 RVA: 0x00021294 File Offset: 0x0001F494
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005D5 RID: 1493 RVA: 0x000212E0 File Offset: 0x0001F4E0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017137, XrefRangeEnd = 1017143, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _HandleSave_b__10_0(MutableObjectState mutableClone)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(mutableClone);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique.NativeMethodInfoPtr__HandleSave_b__10_0_Internal_Void_MutableObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060005D6 RID: 1494 RVA: 0x0002133C File Offset: 0x0001F53C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017143, XrefRangeEnd = 1017173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<ParseUser> _LogInAsync_b__31_0(Task<IObjectState> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique.NativeMethodInfoPtr__LogInAsync_b__31_0_Internal_Task_1_ParseUser_Task_1_IObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseUser>>(intPtr3) : null;
				}
			}

			// Token: 0x060005D7 RID: 1495 RVA: 0x000213AC File Offset: 0x0001F5AC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017173, XrefRangeEnd = 1017203, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<ParseUser> _BecomeAsync_b__33_0(Task<IObjectState> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique.NativeMethodInfoPtr__BecomeAsync_b__33_0_Internal_Task_1_ParseUser_Task_1_IObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseUser>>(intPtr3) : null;
				}
			}

			// Token: 0x060005D8 RID: 1496 RVA: 0x0002141C File Offset: 0x0001F61C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017203, XrefRangeEnd = 1017209, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _LogOutAsync_b__39_0(MutableObjectState mutableClone)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(mutableClone);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique.NativeMethodInfoPtr__LogOutAsync_b__39_0_Internal_Void_MutableObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060005D9 RID: 1497 RVA: 0x00021478 File Offset: 0x0001F678
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique()
			{
				Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique>.NativeClassPtr);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique>.NativeClassPtr, "<>9");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique.NativeFieldInfoPtr___9__10_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique>.NativeClassPtr, "<>9__10_0");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique.NativeFieldInfoPtr___9__31_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique>.NativeClassPtr, "<>9__31_0");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique.NativeFieldInfoPtr___9__33_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique>.NativeClassPtr, "<>9__33_0");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique.NativeFieldInfoPtr___9__39_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique>.NativeClassPtr, "<>9__39_0");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique>.NativeClassPtr, 100664057);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique.NativeMethodInfoPtr__HandleSave_b__10_0_Internal_Void_MutableObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique>.NativeClassPtr, 100664058);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique.NativeMethodInfoPtr__LogInAsync_b__31_0_Internal_Task_1_ParseUser_Task_1_IObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique>.NativeClassPtr, 100664059);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique.NativeMethodInfoPtr__BecomeAsync_b__33_0_Internal_Task_1_ParseUser_Task_1_IObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique>.NativeClassPtr, 100664060);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique.NativeMethodInfoPtr__LogOutAsync_b__39_0_Internal_Void_MutableObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique>.NativeClassPtr, 100664061);
			}

			// Token: 0x060005DA RID: 1498 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700017D RID: 381
			// (get) Token: 0x060005DB RID: 1499 RVA: 0x0002156C File Offset: 0x0001F76C
			// (set) Token: 0x060005DC RID: 1500 RVA: 0x00021597 File Offset: 0x0001F797
			public unsafe static ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700017E RID: 382
			// (get) Token: 0x060005DD RID: 1501 RVA: 0x000215AC File Offset: 0x0001F7AC
			// (set) Token: 0x060005DE RID: 1502 RVA: 0x000215D7 File Offset: 0x0001F7D7
			public unsafe static Action<MutableObjectState> __9__10_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique.NativeFieldInfoPtr___9__10_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MutableObjectState>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique.NativeFieldInfoPtr___9__10_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700017F RID: 383
			// (get) Token: 0x060005DF RID: 1503 RVA: 0x000215EC File Offset: 0x0001F7EC
			// (set) Token: 0x060005E0 RID: 1504 RVA: 0x00021617 File Offset: 0x0001F817
			public unsafe static Func<Task<IObjectState>, Task<ParseUser>> __9__31_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique.NativeFieldInfoPtr___9__31_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<IObjectState>, Task<ParseUser>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique.NativeFieldInfoPtr___9__31_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000180 RID: 384
			// (get) Token: 0x060005E1 RID: 1505 RVA: 0x0002162C File Offset: 0x0001F82C
			// (set) Token: 0x060005E2 RID: 1506 RVA: 0x00021657 File Offset: 0x0001F857
			public unsafe static Func<Task<IObjectState>, Task<ParseUser>> __9__33_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique.NativeFieldInfoPtr___9__33_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<IObjectState>, Task<ParseUser>>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique.NativeFieldInfoPtr___9__33_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000181 RID: 385
			// (get) Token: 0x060005E3 RID: 1507 RVA: 0x0002166C File Offset: 0x0001F86C
			// (set) Token: 0x060005E4 RID: 1508 RVA: 0x00021697 File Offset: 0x0001F897
			public unsafe static Action<MutableObjectState> __9__39_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique.NativeFieldInfoPtr___9__39_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<MutableObjectState>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseUser.ObjectCompilerGeneratedNPrivateSealedObAc1MuFu2TaIO1PaUnique.NativeFieldInfoPtr___9__39_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400044C RID: 1100
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x0400044D RID: 1101
			private static readonly IntPtr NativeFieldInfoPtr___9__10_0;

			// Token: 0x0400044E RID: 1102
			private static readonly IntPtr NativeFieldInfoPtr___9__31_0;

			// Token: 0x0400044F RID: 1103
			private static readonly IntPtr NativeFieldInfoPtr___9__33_0;

			// Token: 0x04000450 RID: 1104
			private static readonly IntPtr NativeFieldInfoPtr___9__39_0;

			// Token: 0x04000451 RID: 1105
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000452 RID: 1106
			private static readonly IntPtr NativeMethodInfoPtr__HandleSave_b__10_0_Internal_Void_MutableObjectState_0;

			// Token: 0x04000453 RID: 1107
			private static readonly IntPtr NativeMethodInfoPtr__LogInAsync_b__31_0_Internal_Task_1_ParseUser_Task_1_IObjectState_0;

			// Token: 0x04000454 RID: 1108
			private static readonly IntPtr NativeMethodInfoPtr__BecomeAsync_b__33_0_Internal_Task_1_ParseUser_Task_1_IObjectState_0;

			// Token: 0x04000455 RID: 1109
			private static readonly IntPtr NativeMethodInfoPtr__LogOutAsync_b__39_0_Internal_Void_MutableObjectState_0;
		}

		// Token: 0x020000A2 RID: 162
		[ObfuscatedName("Parse.ParseUser/<>c__DisplayClass17_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStneUnique : Object
		{
			// Token: 0x060005E5 RID: 1509 RVA: 0x000216AC File Offset: 0x0001F8AC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStneUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedStneUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedStneUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005E6 RID: 1510 RVA: 0x000216F8 File Offset: 0x0001F8F8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017209, XrefRangeEnd = 1017214, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void _SetSessionTokenAsync_b__0(MutableObjectState mutableClone)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(mutableClone);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedStneUnique.NativeMethodInfoPtr__SetSessionTokenAsync_b__0_Internal_Void_MutableObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060005E7 RID: 1511 RVA: 0x00021754 File Offset: 0x0001F954
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStneUnique()
			{
				Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedStneUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, "<>c__DisplayClass17_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedStneUnique>.NativeClassPtr);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedStneUnique.NativeFieldInfoPtr_newSessionToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedStneUnique>.NativeClassPtr, "newSessionToken");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedStneUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedStneUnique>.NativeClassPtr, 100664062);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedStneUnique.NativeMethodInfoPtr__SetSessionTokenAsync_b__0_Internal_Void_MutableObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedStneUnique>.NativeClassPtr, 100664063);
			}

			// Token: 0x060005E8 RID: 1512 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedStneUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000182 RID: 386
			// (get) Token: 0x060005E9 RID: 1513 RVA: 0x000217BC File Offset: 0x0001F9BC
			// (set) Token: 0x060005EA RID: 1514 RVA: 0x000217E5 File Offset: 0x0001F9E5
			public unsafe string newSessionToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedStneUnique.NativeFieldInfoPtr_newSessionToken);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedStneUnique.NativeFieldInfoPtr_newSessionToken), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x04000456 RID: 1110
			private static readonly IntPtr NativeFieldInfoPtr_newSessionToken;

			// Token: 0x04000457 RID: 1111
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000458 RID: 1112
			private static readonly IntPtr NativeMethodInfoPtr__SetSessionTokenAsync_b__0_Internal_Void_MutableObjectState_0;
		}

		// Token: 0x020000A3 RID: 163
		[ObfuscatedName("Parse.ParseUser/<>c__DisplayClass27_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique : Object
		{
			// Token: 0x060005EB RID: 1515 RVA: 0x0002180C File Offset: 0x0001FA0C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005EC RID: 1516 RVA: 0x00021858 File Offset: 0x0001FA58
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017214, XrefRangeEnd = 1017221, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<IObjectState> _SignUpAsync_b__0(Task _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique.NativeMethodInfoPtr__SignUpAsync_b__0_Internal_Task_1_IObjectState_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IObjectState>>(intPtr3) : null;
				}
			}

			// Token: 0x060005ED RID: 1517 RVA: 0x000218C8 File Offset: 0x0001FAC8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017221, XrefRangeEnd = 1017226, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<IObjectState> _SignUpAsync_b__1(Task<IObjectState> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique.NativeMethodInfoPtr__SignUpAsync_b__1_Internal_Task_1_IObjectState_Task_1_IObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<IObjectState>>(intPtr3) : null;
				}
			}

			// Token: 0x060005EE RID: 1518 RVA: 0x00021938 File Offset: 0x0001FB38
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017226, XrefRangeEnd = 1017230, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _SignUpAsync_b__2(Task<IObjectState> _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique.NativeMethodInfoPtr__SignUpAsync_b__2_Internal_Task_Task_1_IObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x060005EF RID: 1519 RVA: 0x000219A8 File Offset: 0x0001FBA8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique()
			{
				Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, "<>c__DisplayClass27_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique>.NativeClassPtr);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique.NativeFieldInfoPtr_field_Public_ParseUser_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique>.NativeClassPtr, "<>4__this");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique.NativeFieldInfoPtr_currentOperations = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique>.NativeClassPtr, "currentOperations");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique>.NativeClassPtr, "cancellationToken");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique>.NativeClassPtr, 100664064);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique.NativeMethodInfoPtr__SignUpAsync_b__0_Internal_Task_1_IObjectState_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique>.NativeClassPtr, 100664065);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique.NativeMethodInfoPtr__SignUpAsync_b__1_Internal_Task_1_IObjectState_Task_1_IObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique>.NativeClassPtr, 100664066);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique.NativeMethodInfoPtr__SignUpAsync_b__2_Internal_Task_Task_1_IObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique>.NativeClassPtr, 100664067);
			}

			// Token: 0x060005F0 RID: 1520 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000183 RID: 387
			// (get) Token: 0x060005F1 RID: 1521 RVA: 0x00021A60 File Offset: 0x0001FC60
			// (set) Token: 0x060005F2 RID: 1522 RVA: 0x00021A94 File Offset: 0x0001FC94
			public unsafe ParseUser field_Public_ParseUser_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique.NativeFieldInfoPtr_field_Public_ParseUser_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseUser>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique.NativeFieldInfoPtr_field_Public_ParseUser_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000184 RID: 388
			// (get) Token: 0x060005F3 RID: 1523 RVA: 0x00021ABC File Offset: 0x0001FCBC
			// (set) Token: 0x060005F4 RID: 1524 RVA: 0x00021AF0 File Offset: 0x0001FCF0
			public unsafe IDictionary<string, IParseFieldOperation> currentOperations
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique.NativeFieldInfoPtr_currentOperations);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, IParseFieldOperation>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique.NativeFieldInfoPtr_currentOperations), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000185 RID: 389
			// (get) Token: 0x060005F5 RID: 1525 RVA: 0x00021B18 File Offset: 0x0001FD18
			// (set) Token: 0x060005F6 RID: 1526 RVA: 0x00021B4A File Offset: 0x0001FD4A
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaID2StIPcuCacaUnique.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04000459 RID: 1113
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ParseUser_0;

			// Token: 0x0400045A RID: 1114
			private static readonly IntPtr NativeFieldInfoPtr_currentOperations;

			// Token: 0x0400045B RID: 1115
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x0400045C RID: 1116
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400045D RID: 1117
			private static readonly IntPtr NativeMethodInfoPtr__SignUpAsync_b__0_Internal_Task_1_IObjectState_Task_0;

			// Token: 0x0400045E RID: 1118
			private static readonly IntPtr NativeMethodInfoPtr__SignUpAsync_b__1_Internal_Task_1_IObjectState_Task_1_IObjectState_0;

			// Token: 0x0400045F RID: 1119
			private static readonly IntPtr NativeMethodInfoPtr__SignUpAsync_b__2_Internal_Task_Task_1_IObjectState_0;
		}

		// Token: 0x020000A4 RID: 164
		[ObfuscatedName("Parse.ParseUser/<>c__DisplayClass29_0")]
		public new sealed class ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0 : Object
		{
			// Token: 0x060005F7 RID: 1527 RVA: 0x00021B80 File Offset: 0x0001FD80
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060005F8 RID: 1528 RVA: 0x00021BCC File Offset: 0x0001FDCC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017230, XrefRangeEnd = 1017232, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _SignUpAsync_b__0(Task toAwait)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0.NativeMethodInfoPtr__SignUpAsync_b__0_Internal_Task_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x060005F9 RID: 1529 RVA: 0x00021C3C File Offset: 0x0001FE3C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0()
			{
				Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, "<>c__DisplayClass29_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0>.NativeClassPtr);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0.NativeFieldInfoPtr_field_Public_ParseUser_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0>.NativeClassPtr, "<>4__this");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0>.NativeClassPtr, "cancellationToken");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0>.NativeClassPtr, 100664068);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0.NativeMethodInfoPtr__SignUpAsync_b__0_Internal_Task_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0>.NativeClassPtr, 100664069);
			}

			// Token: 0x060005FA RID: 1530 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000186 RID: 390
			// (get) Token: 0x060005FB RID: 1531 RVA: 0x00021CB8 File Offset: 0x0001FEB8
			// (set) Token: 0x060005FC RID: 1532 RVA: 0x00021CEC File Offset: 0x0001FEEC
			public unsafe ParseUser field_Public_ParseUser_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0.NativeFieldInfoPtr_field_Public_ParseUser_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseUser>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0.NativeFieldInfoPtr_field_Public_ParseUser_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000187 RID: 391
			// (get) Token: 0x060005FD RID: 1533 RVA: 0x00021D14 File Offset: 0x0001FF14
			// (set) Token: 0x060005FE RID: 1534 RVA: 0x00021D46 File Offset: 0x0001FF46
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa0.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04000460 RID: 1120
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ParseUser_0;

			// Token: 0x04000461 RID: 1121
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04000462 RID: 1122
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000463 RID: 1123
			private static readonly IntPtr NativeMethodInfoPtr__SignUpAsync_b__0_Internal_Task_Task_0;
		}

		// Token: 0x020000A5 RID: 165
		[ObfuscatedName("Parse.ParseUser/<>c__DisplayClass31_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa0 : Object
		{
			// Token: 0x060005FF RID: 1535 RVA: 0x00021D7C File Offset: 0x0001FF7C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000600 RID: 1536 RVA: 0x00021DC8 File Offset: 0x0001FFC8
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ParseUser _LogInAsync_b__1(Task _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa0.NativeMethodInfoPtr__LogInAsync_b__1_Internal_ParseUser_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseUser>(intPtr3) : null;
				}
			}

			// Token: 0x06000601 RID: 1537 RVA: 0x00021E38 File Offset: 0x00020038
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa0()
			{
				Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, "<>c__DisplayClass31_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa0>.NativeClassPtr);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa0.NativeFieldInfoPtr_user = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa0>.NativeClassPtr, "user");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa0>.NativeClassPtr, 100664070);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa0.NativeMethodInfoPtr__LogInAsync_b__1_Internal_ParseUser_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa0>.NativeClassPtr, 100664071);
			}

			// Token: 0x06000602 RID: 1538 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000188 RID: 392
			// (get) Token: 0x06000603 RID: 1539 RVA: 0x00021EA0 File Offset: 0x000200A0
			// (set) Token: 0x06000604 RID: 1540 RVA: 0x00021ED4 File Offset: 0x000200D4
			public unsafe ParseUser user
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa0.NativeFieldInfoPtr_user);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseUser>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa0.NativeFieldInfoPtr_user), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000464 RID: 1124
			private static readonly IntPtr NativeFieldInfoPtr_user;

			// Token: 0x04000465 RID: 1125
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000466 RID: 1126
			private static readonly IntPtr NativeMethodInfoPtr__LogInAsync_b__1_Internal_ParseUser_Task_0;
		}

		// Token: 0x020000A6 RID: 166
		[ObfuscatedName("Parse.ParseUser/<>c__DisplayClass33_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa1 : Object
		{
			// Token: 0x06000605 RID: 1541 RVA: 0x00021EFC File Offset: 0x000200FC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000606 RID: 1542 RVA: 0x00021F48 File Offset: 0x00020148
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ParseUser _BecomeAsync_b__1(Task _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa1.NativeMethodInfoPtr__BecomeAsync_b__1_Internal_ParseUser_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseUser>(intPtr3) : null;
				}
			}

			// Token: 0x06000607 RID: 1543 RVA: 0x00021FB8 File Offset: 0x000201B8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa1()
			{
				Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, "<>c__DisplayClass33_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa1>.NativeClassPtr);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa1.NativeFieldInfoPtr_user = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa1>.NativeClassPtr, "user");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa1>.NativeClassPtr, 100664072);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa1.NativeMethodInfoPtr__BecomeAsync_b__1_Internal_ParseUser_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa1>.NativeClassPtr, 100664073);
			}

			// Token: 0x06000608 RID: 1544 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000189 RID: 393
			// (get) Token: 0x06000609 RID: 1545 RVA: 0x00022020 File Offset: 0x00020220
			// (set) Token: 0x0600060A RID: 1546 RVA: 0x00022054 File Offset: 0x00020254
			public unsafe ParseUser user
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa1.NativeFieldInfoPtr_user);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseUser>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPausVo_PaTa1.NativeFieldInfoPtr_user), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000467 RID: 1127
			private static readonly IntPtr NativeFieldInfoPtr_user;

			// Token: 0x04000468 RID: 1128
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000469 RID: 1129
			private static readonly IntPtr NativeMethodInfoPtr__BecomeAsync_b__1_Internal_ParseUser_Task_0;
		}

		// Token: 0x020000A7 RID: 167
		[ObfuscatedName("Parse.ParseUser/<>c__DisplayClass35_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedTa1PatUnique : Object
		{
			// Token: 0x0600060B RID: 1547 RVA: 0x0002207C File Offset: 0x0002027C
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedTa1PatUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedTa1PatUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedTa1PatUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600060C RID: 1548 RVA: 0x000220C8 File Offset: 0x000202C8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017232, XrefRangeEnd = 1017236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ParseObject _FetchAsyncInternal_b__1(Task _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedTa1PatUnique.NativeMethodInfoPtr__FetchAsyncInternal_b__1_Internal_ParseObject_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseObject>(intPtr3) : null;
				}
			}

			// Token: 0x0600060D RID: 1549 RVA: 0x00022138 File Offset: 0x00020338
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedTa1PatUnique()
			{
				Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedTa1PatUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, "<>c__DisplayClass35_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedTa1PatUnique>.NativeClassPtr);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedTa1PatUnique.NativeFieldInfoPtr_t = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedTa1PatUnique>.NativeClassPtr, "t");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedTa1PatUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedTa1PatUnique>.NativeClassPtr, 100664074);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedTa1PatUnique.NativeMethodInfoPtr__FetchAsyncInternal_b__1_Internal_ParseObject_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedTa1PatUnique>.NativeClassPtr, 100664075);
			}

			// Token: 0x0600060E RID: 1550 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedTa1PatUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700018A RID: 394
			// (get) Token: 0x0600060F RID: 1551 RVA: 0x000221A0 File Offset: 0x000203A0
			// (set) Token: 0x06000610 RID: 1552 RVA: 0x000221D4 File Offset: 0x000203D4
			public unsafe Task<ParseObject> t
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedTa1PatUnique.NativeFieldInfoPtr_t);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Task<ParseObject>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedTa1PatUnique.NativeFieldInfoPtr_t), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400046A RID: 1130
			private static readonly IntPtr NativeFieldInfoPtr_t;

			// Token: 0x0400046B RID: 1131
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400046C RID: 1132
			private static readonly IntPtr NativeMethodInfoPtr__FetchAsyncInternal_b__1_Internal_ParseObject_Task_0;
		}

		// Token: 0x020000A8 RID: 168
		[ObfuscatedName("Parse.ParseUser/<>c__DisplayClass38_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa0 : Object
		{
			// Token: 0x06000611 RID: 1553 RVA: 0x000221FC File Offset: 0x000203FC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa0()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa0>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa0.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000612 RID: 1554 RVA: 0x00022248 File Offset: 0x00020448
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017236, XrefRangeEnd = 1017260, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _LogOutAsync_b__0(Task<ParseUser> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa0.NativeMethodInfoPtr__LogOutAsync_b__0_Internal_Task_Task_1_ParseUser_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x06000613 RID: 1555 RVA: 0x000222B8 File Offset: 0x000204B8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa0()
			{
				Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa0>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, "<>c__DisplayClass38_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa0>.NativeClassPtr);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa0.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa0>.NativeClassPtr, "cancellationToken");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa0.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa0>.NativeClassPtr, 100664076);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa0.NativeMethodInfoPtr__LogOutAsync_b__0_Internal_Task_Task_1_ParseUser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa0>.NativeClassPtr, 100664077);
			}

			// Token: 0x06000614 RID: 1556 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa0(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700018B RID: 395
			// (get) Token: 0x06000615 RID: 1557 RVA: 0x00022320 File Offset: 0x00020520
			// (set) Token: 0x06000616 RID: 1558 RVA: 0x00022352 File Offset: 0x00020552
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa0.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa0.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x0400046D RID: 1133
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x0400046E RID: 1134
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400046F RID: 1135
			private static readonly IntPtr NativeMethodInfoPtr__LogOutAsync_b__0_Internal_Task_Task_1_ParseUser_0;
		}

		// Token: 0x020000A9 RID: 169
		[ObfuscatedName("Parse.ParseUser/<>c__DisplayClass38_1")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPausObUnique : Object
		{
			// Token: 0x06000617 RID: 1559 RVA: 0x00022388 File Offset: 0x00020588
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPausObUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPausObUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedPausObUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000618 RID: 1560 RVA: 0x000223D4 File Offset: 0x000205D4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017260, XrefRangeEnd = 1017262, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _LogOutAsync_b__1(Task toAwait)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedPausObUnique.NativeMethodInfoPtr__LogOutAsync_b__1_Internal_Task_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x06000619 RID: 1561 RVA: 0x00022444 File Offset: 0x00020644
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPausObUnique()
			{
				Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPausObUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, "<>c__DisplayClass38_1");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPausObUnique>.NativeClassPtr);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPausObUnique.NativeFieldInfoPtr_user = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPausObUnique>.NativeClassPtr, "user");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPausObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa0_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPausObUnique>.NativeClassPtr, "CS$<>8__locals1");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPausObUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPausObUnique>.NativeClassPtr, 100664078);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPausObUnique.NativeMethodInfoPtr__LogOutAsync_b__1_Internal_Task_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPausObUnique>.NativeClassPtr, 100664079);
			}

			// Token: 0x0600061A RID: 1562 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedPausObUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700018C RID: 396
			// (get) Token: 0x0600061B RID: 1563 RVA: 0x000224C0 File Offset: 0x000206C0
			// (set) Token: 0x0600061C RID: 1564 RVA: 0x000224F4 File Offset: 0x000206F4
			public unsafe ParseUser user
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPausObUnique.NativeFieldInfoPtr_user);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseUser>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPausObUnique.NativeFieldInfoPtr_user), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700018D RID: 397
			// (get) Token: 0x0600061D RID: 1565 RVA: 0x0002251C File Offset: 0x0002071C
			// (set) Token: 0x0600061E RID: 1566 RVA: 0x00022550 File Offset: 0x00020750
			public unsafe ParseUser.ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa0 field_Public_ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa0_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPausObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa0_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseUser.ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa0>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPausObUnique.NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa0_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x04000470 RID: 1136
			private static readonly IntPtr NativeFieldInfoPtr_user;

			// Token: 0x04000471 RID: 1137
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa0_0;

			// Token: 0x04000472 RID: 1138
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000473 RID: 1139
			private static readonly IntPtr NativeMethodInfoPtr__LogOutAsync_b__1_Internal_Task_Task_0;
		}

		// Token: 0x020000AA RID: 170
		[ObfuscatedName("Parse.ParseUser/<>c__DisplayClass53_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa1 : Object
		{
			// Token: 0x0600061F RID: 1567 RVA: 0x00022578 File Offset: 0x00020778
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000620 RID: 1568 RVA: 0x000225C4 File Offset: 0x000207C4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017262, XrefRangeEnd = 1017267, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _EnableRevocableSessionAsync_b__0(Task<ParseUser> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa1.NativeMethodInfoPtr__EnableRevocableSessionAsync_b__0_Internal_Task_Task_1_ParseUser_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x06000621 RID: 1569 RVA: 0x00022634 File Offset: 0x00020834
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa1()
			{
				Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, "<>c__DisplayClass53_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa1>.NativeClassPtr);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa1.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa1>.NativeClassPtr, "cancellationToken");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa1>.NativeClassPtr, 100664080);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa1.NativeMethodInfoPtr__EnableRevocableSessionAsync_b__0_Internal_Task_Task_1_ParseUser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa1>.NativeClassPtr, 100664081);
			}

			// Token: 0x06000622 RID: 1570 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700018E RID: 398
			// (get) Token: 0x06000623 RID: 1571 RVA: 0x0002269C File Offset: 0x0002089C
			// (set) Token: 0x06000624 RID: 1572 RVA: 0x000226CE File Offset: 0x000208CE
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa1.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedCacaVoTat1TaPa1.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04000474 RID: 1140
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04000475 RID: 1141
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000476 RID: 1142
			private static readonly IntPtr NativeMethodInfoPtr__EnableRevocableSessionAsync_b__0_Internal_Task_Task_1_ParseUser_0;
		}

		// Token: 0x020000AB RID: 171
		[ObfuscatedName("Parse.ParseUser/<>c__DisplayClass58_0")]
		public new sealed class ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1 : Object
		{
			// Token: 0x06000625 RID: 1573 RVA: 0x00022704 File Offset: 0x00020904
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000626 RID: 1574 RVA: 0x00022750 File Offset: 0x00020950
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017267, XrefRangeEnd = 1017298, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _UpgradeToRevocableSessionAsync_b__0(Task toAwait)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1.NativeMethodInfoPtr__UpgradeToRevocableSessionAsync_b__0_Internal_Task_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x06000627 RID: 1575 RVA: 0x000227C0 File Offset: 0x000209C0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1()
			{
				Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, "<>c__DisplayClass58_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1>.NativeClassPtr);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1.NativeFieldInfoPtr_field_Public_ParseUser_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1>.NativeClassPtr, "<>4__this");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1>.NativeClassPtr, "cancellationToken");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1>.NativeClassPtr, 100664082);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1.NativeMethodInfoPtr__UpgradeToRevocableSessionAsync_b__0_Internal_Task_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1>.NativeClassPtr, 100664083);
			}

			// Token: 0x06000628 RID: 1576 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700018F RID: 399
			// (get) Token: 0x06000629 RID: 1577 RVA: 0x0002283C File Offset: 0x00020A3C
			// (set) Token: 0x0600062A RID: 1578 RVA: 0x00022870 File Offset: 0x00020A70
			public unsafe ParseUser field_Public_ParseUser_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1.NativeFieldInfoPtr_field_Public_ParseUser_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseUser>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1.NativeFieldInfoPtr_field_Public_ParseUser_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000190 RID: 400
			// (get) Token: 0x0600062B RID: 1579 RVA: 0x00022898 File Offset: 0x00020A98
			// (set) Token: 0x0600062C RID: 1580 RVA: 0x000228CA File Offset: 0x00020ACA
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaCacaVoTatoTa1.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04000477 RID: 1143
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ParseUser_0;

			// Token: 0x04000478 RID: 1144
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04000479 RID: 1145
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400047A RID: 1146
			private static readonly IntPtr NativeMethodInfoPtr__UpgradeToRevocableSessionAsync_b__0_Internal_Task_Task_0;
		}

		// Token: 0x020000AC RID: 172
		[ObfuscatedName("Parse.ParseUser/<>c__DisplayClass59_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStseCacaPaUnique : Object
		{
			// Token: 0x0600062D RID: 1581 RVA: 0x00022900 File Offset: 0x00020B00
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStseCacaPaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedStseCacaPaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedStseCacaPaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600062E RID: 1582 RVA: 0x0002294C File Offset: 0x00020B4C
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017298, XrefRangeEnd = 1017302, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<string> _UpgradeToRevocableSessionAsync_b__0(Task _)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(_);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedStseCacaPaUnique.NativeMethodInfoPtr__UpgradeToRevocableSessionAsync_b__0_Internal_Task_1_String_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
				}
			}

			// Token: 0x0600062F RID: 1583 RVA: 0x000229BC File Offset: 0x00020BBC
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017302, XrefRangeEnd = 1017326, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _UpgradeToRevocableSessionAsync_b__1(Task<string> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedStseCacaPaUnique.NativeMethodInfoPtr__UpgradeToRevocableSessionAsync_b__1_Internal_Task_Task_1_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x06000630 RID: 1584 RVA: 0x00022A2C File Offset: 0x00020C2C
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStseCacaPaUnique()
			{
				Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedStseCacaPaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, "<>c__DisplayClass59_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedStseCacaPaUnique>.NativeClassPtr);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedStseCacaPaUnique.NativeFieldInfoPtr_sessionToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedStseCacaPaUnique>.NativeClassPtr, "sessionToken");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedStseCacaPaUnique.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedStseCacaPaUnique>.NativeClassPtr, "cancellationToken");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedStseCacaPaUnique.NativeFieldInfoPtr_field_Public_ParseUser_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedStseCacaPaUnique>.NativeClassPtr, "<>4__this");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedStseCacaPaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedStseCacaPaUnique>.NativeClassPtr, 100664084);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedStseCacaPaUnique.NativeMethodInfoPtr__UpgradeToRevocableSessionAsync_b__0_Internal_Task_1_String_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedStseCacaPaUnique>.NativeClassPtr, 100664085);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedStseCacaPaUnique.NativeMethodInfoPtr__UpgradeToRevocableSessionAsync_b__1_Internal_Task_Task_1_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedStseCacaPaUnique>.NativeClassPtr, 100664086);
			}

			// Token: 0x06000631 RID: 1585 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedStseCacaPaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000191 RID: 401
			// (get) Token: 0x06000632 RID: 1586 RVA: 0x00022AD0 File Offset: 0x00020CD0
			// (set) Token: 0x06000633 RID: 1587 RVA: 0x00022AF9 File Offset: 0x00020CF9
			public unsafe string sessionToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedStseCacaPaUnique.NativeFieldInfoPtr_sessionToken);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedStseCacaPaUnique.NativeFieldInfoPtr_sessionToken), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000192 RID: 402
			// (get) Token: 0x06000634 RID: 1588 RVA: 0x00022B20 File Offset: 0x00020D20
			// (set) Token: 0x06000635 RID: 1589 RVA: 0x00022B52 File Offset: 0x00020D52
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedStseCacaPaUnique.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedStseCacaPaUnique.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x17000193 RID: 403
			// (get) Token: 0x06000636 RID: 1590 RVA: 0x00022B88 File Offset: 0x00020D88
			// (set) Token: 0x06000637 RID: 1591 RVA: 0x00022BBC File Offset: 0x00020DBC
			public unsafe ParseUser field_Public_ParseUser_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedStseCacaPaUnique.NativeFieldInfoPtr_field_Public_ParseUser_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseUser>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedStseCacaPaUnique.NativeFieldInfoPtr_field_Public_ParseUser_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400047B RID: 1147
			private static readonly IntPtr NativeFieldInfoPtr_sessionToken;

			// Token: 0x0400047C RID: 1148
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x0400047D RID: 1149
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ParseUser_0;

			// Token: 0x0400047E RID: 1150
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400047F RID: 1151
			private static readonly IntPtr NativeMethodInfoPtr__UpgradeToRevocableSessionAsync_b__0_Internal_Task_1_String_Task_0;

			// Token: 0x04000480 RID: 1152
			private static readonly IntPtr NativeMethodInfoPtr__UpgradeToRevocableSessionAsync_b__1_Internal_Task_Task_1_String_0;
		}

		// Token: 0x020000AD RID: 173
		[ObfuscatedName("Parse.ParseUser/<>c__DisplayClass69_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPaStauID2ObStdaCacaUnique : Object
		{
			// Token: 0x06000638 RID: 1592 RVA: 0x00022BE4 File Offset: 0x00020DE4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPaStauID2ObStdaCacaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauID2ObStdaCacaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauID2ObStdaCacaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000639 RID: 1593 RVA: 0x00022C30 File Offset: 0x00020E30
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017326, XrefRangeEnd = 1017346, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _LinkWithAsync_b__0(Task toAwait)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(toAwait);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauID2ObStdaCacaUnique.NativeMethodInfoPtr__LinkWithAsync_b__0_Internal_Task_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x0600063A RID: 1594 RVA: 0x00022CA0 File Offset: 0x00020EA0
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPaStauID2ObStdaCacaUnique()
			{
				Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauID2ObStdaCacaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, "<>c__DisplayClass69_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauID2ObStdaCacaUnique>.NativeClassPtr);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauID2ObStdaCacaUnique.NativeFieldInfoPtr_field_Public_ParseUser_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauID2ObStdaCacaUnique>.NativeClassPtr, "<>4__this");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauID2ObStdaCacaUnique.NativeFieldInfoPtr_authType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauID2ObStdaCacaUnique>.NativeClassPtr, "authType");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauID2ObStdaCacaUnique.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauID2ObStdaCacaUnique>.NativeClassPtr, "data");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauID2ObStdaCacaUnique.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauID2ObStdaCacaUnique>.NativeClassPtr, "cancellationToken");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauID2ObStdaCacaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauID2ObStdaCacaUnique>.NativeClassPtr, 100664087);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauID2ObStdaCacaUnique.NativeMethodInfoPtr__LinkWithAsync_b__0_Internal_Task_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauID2ObStdaCacaUnique>.NativeClassPtr, 100664088);
			}

			// Token: 0x0600063B RID: 1595 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedPaStauID2ObStdaCacaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000194 RID: 404
			// (get) Token: 0x0600063C RID: 1596 RVA: 0x00022D44 File Offset: 0x00020F44
			// (set) Token: 0x0600063D RID: 1597 RVA: 0x00022D78 File Offset: 0x00020F78
			public unsafe ParseUser field_Public_ParseUser_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauID2ObStdaCacaUnique.NativeFieldInfoPtr_field_Public_ParseUser_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseUser>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauID2ObStdaCacaUnique.NativeFieldInfoPtr_field_Public_ParseUser_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000195 RID: 405
			// (get) Token: 0x0600063E RID: 1598 RVA: 0x00022DA0 File Offset: 0x00020FA0
			// (set) Token: 0x0600063F RID: 1599 RVA: 0x00022DC9 File Offset: 0x00020FC9
			public unsafe string authType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauID2ObStdaCacaUnique.NativeFieldInfoPtr_authType);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauID2ObStdaCacaUnique.NativeFieldInfoPtr_authType), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x17000196 RID: 406
			// (get) Token: 0x06000640 RID: 1600 RVA: 0x00022DF0 File Offset: 0x00020FF0
			// (set) Token: 0x06000641 RID: 1601 RVA: 0x00022E24 File Offset: 0x00021024
			public unsafe IDictionary<string, Object> data
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauID2ObStdaCacaUnique.NativeFieldInfoPtr_data);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauID2ObStdaCacaUnique.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000197 RID: 407
			// (get) Token: 0x06000642 RID: 1602 RVA: 0x00022E4C File Offset: 0x0002104C
			// (set) Token: 0x06000643 RID: 1603 RVA: 0x00022E7E File Offset: 0x0002107E
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauID2ObStdaCacaUnique.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauID2ObStdaCacaUnique.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04000481 RID: 1153
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ParseUser_0;

			// Token: 0x04000482 RID: 1154
			private static readonly IntPtr NativeFieldInfoPtr_authType;

			// Token: 0x04000483 RID: 1155
			private static readonly IntPtr NativeFieldInfoPtr_data;

			// Token: 0x04000484 RID: 1156
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04000485 RID: 1157
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000486 RID: 1158
			private static readonly IntPtr NativeMethodInfoPtr__LinkWithAsync_b__0_Internal_Task_Task_0;
		}

		// Token: 0x020000AE RID: 174
		[ObfuscatedName("Parse.ParseUser/<>c__DisplayClass70_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPaStauCacaUnique : Object
		{
			// Token: 0x06000644 RID: 1604 RVA: 0x00022EB4 File Offset: 0x000210B4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPaStauCacaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauCacaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauCacaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000645 RID: 1605 RVA: 0x00022F00 File Offset: 0x00021100
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017346, XrefRangeEnd = 1017350, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _LinkWithAsync_b__0(Task<IDictionary<string, Object>> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauCacaUnique.NativeMethodInfoPtr__LinkWithAsync_b__0_Internal_Task_Task_1_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x06000646 RID: 1606 RVA: 0x00022F70 File Offset: 0x00021170
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPaStauCacaUnique()
			{
				Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauCacaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, "<>c__DisplayClass70_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauCacaUnique>.NativeClassPtr);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauCacaUnique.NativeFieldInfoPtr_field_Public_ParseUser_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauCacaUnique>.NativeClassPtr, "<>4__this");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauCacaUnique.NativeFieldInfoPtr_authType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauCacaUnique>.NativeClassPtr, "authType");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauCacaUnique.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauCacaUnique>.NativeClassPtr, "cancellationToken");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauCacaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauCacaUnique>.NativeClassPtr, 100664089);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauCacaUnique.NativeMethodInfoPtr__LinkWithAsync_b__0_Internal_Task_Task_1_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauCacaUnique>.NativeClassPtr, 100664090);
			}

			// Token: 0x06000647 RID: 1607 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedPaStauCacaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000198 RID: 408
			// (get) Token: 0x06000648 RID: 1608 RVA: 0x00023000 File Offset: 0x00021200
			// (set) Token: 0x06000649 RID: 1609 RVA: 0x00023034 File Offset: 0x00021234
			public unsafe ParseUser field_Public_ParseUser_0
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauCacaUnique.NativeFieldInfoPtr_field_Public_ParseUser_0);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseUser>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauCacaUnique.NativeFieldInfoPtr_field_Public_ParseUser_0), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000199 RID: 409
			// (get) Token: 0x0600064A RID: 1610 RVA: 0x0002305C File Offset: 0x0002125C
			// (set) Token: 0x0600064B RID: 1611 RVA: 0x00023085 File Offset: 0x00021285
			public unsafe string authType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauCacaUnique.NativeFieldInfoPtr_authType);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauCacaUnique.NativeFieldInfoPtr_authType), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700019A RID: 410
			// (get) Token: 0x0600064C RID: 1612 RVA: 0x000230AC File Offset: 0x000212AC
			// (set) Token: 0x0600064D RID: 1613 RVA: 0x000230DE File Offset: 0x000212DE
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauCacaUnique.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPaStauCacaUnique.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04000487 RID: 1159
			private static readonly IntPtr NativeFieldInfoPtr_field_Public_ParseUser_0;

			// Token: 0x04000488 RID: 1160
			private static readonly IntPtr NativeFieldInfoPtr_authType;

			// Token: 0x04000489 RID: 1161
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x0400048A RID: 1162
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x0400048B RID: 1163
			private static readonly IntPtr NativeMethodInfoPtr__LinkWithAsync_b__0_Internal_Task_Task_1_IDictionary_2_String_Object_0;
		}

		// Token: 0x020000AF RID: 175
		[ObfuscatedName("Parse.ParseUser/<>c__DisplayClass73_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedPausStauID2ObStdaUnique : Object
		{
			// Token: 0x0600064E RID: 1614 RVA: 0x00023114 File Offset: 0x00021314
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedPausStauID2ObStdaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPausStauID2ObStdaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedPausStauID2ObStdaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600064F RID: 1615 RVA: 0x00023160 File Offset: 0x00021360
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017350, XrefRangeEnd = 1017392, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task _LogInWithAsync_b__0(Task<IObjectState> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedPausStauID2ObStdaUnique.NativeMethodInfoPtr__LogInWithAsync_b__0_Internal_Task_Task_1_IObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
				}
			}

			// Token: 0x06000650 RID: 1616 RVA: 0x000231D0 File Offset: 0x000213D0
			[CallerCount(55)]
			[CachedScanResults(RefRangeStart = 29399, RefRangeEnd = 29454, XrefRangeStart = 29399, XrefRangeEnd = 29454, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ParseUser _LogInWithAsync_b__1(Task t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedPausStauID2ObStdaUnique.NativeMethodInfoPtr__LogInWithAsync_b__1_Internal_ParseUser_Task_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseUser>(intPtr3) : null;
				}
			}

			// Token: 0x06000651 RID: 1617 RVA: 0x00023240 File Offset: 0x00021440
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedPausStauID2ObStdaUnique()
			{
				Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPausStauID2ObStdaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, "<>c__DisplayClass73_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPausStauID2ObStdaUnique>.NativeClassPtr);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPausStauID2ObStdaUnique.NativeFieldInfoPtr_user = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPausStauID2ObStdaUnique>.NativeClassPtr, "user");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPausStauID2ObStdaUnique.NativeFieldInfoPtr_authType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPausStauID2ObStdaUnique>.NativeClassPtr, "authType");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPausStauID2ObStdaUnique.NativeFieldInfoPtr_data = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPausStauID2ObStdaUnique>.NativeClassPtr, "data");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPausStauID2ObStdaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPausStauID2ObStdaUnique>.NativeClassPtr, 100664091);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPausStauID2ObStdaUnique.NativeMethodInfoPtr__LogInWithAsync_b__0_Internal_Task_Task_1_IObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPausStauID2ObStdaUnique>.NativeClassPtr, 100664092);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedPausStauID2ObStdaUnique.NativeMethodInfoPtr__LogInWithAsync_b__1_Internal_ParseUser_Task_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedPausStauID2ObStdaUnique>.NativeClassPtr, 100664093);
			}

			// Token: 0x06000652 RID: 1618 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedPausStauID2ObStdaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700019B RID: 411
			// (get) Token: 0x06000653 RID: 1619 RVA: 0x000232E4 File Offset: 0x000214E4
			// (set) Token: 0x06000654 RID: 1620 RVA: 0x00023318 File Offset: 0x00021518
			public unsafe ParseUser user
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPausStauID2ObStdaUnique.NativeFieldInfoPtr_user);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseUser>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPausStauID2ObStdaUnique.NativeFieldInfoPtr_user), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700019C RID: 412
			// (get) Token: 0x06000655 RID: 1621 RVA: 0x00023340 File Offset: 0x00021540
			// (set) Token: 0x06000656 RID: 1622 RVA: 0x00023369 File Offset: 0x00021569
			public unsafe string authType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPausStauID2ObStdaUnique.NativeFieldInfoPtr_authType);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPausStauID2ObStdaUnique.NativeFieldInfoPtr_authType), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700019D RID: 413
			// (get) Token: 0x06000657 RID: 1623 RVA: 0x00023390 File Offset: 0x00021590
			// (set) Token: 0x06000658 RID: 1624 RVA: 0x000233C4 File Offset: 0x000215C4
			public unsafe IDictionary<string, Object> data
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPausStauID2ObStdaUnique.NativeFieldInfoPtr_data);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<IDictionary<string, Object>>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedPausStauID2ObStdaUnique.NativeFieldInfoPtr_data), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400048C RID: 1164
			private static readonly IntPtr NativeFieldInfoPtr_user;

			// Token: 0x0400048D RID: 1165
			private static readonly IntPtr NativeFieldInfoPtr_authType;

			// Token: 0x0400048E RID: 1166
			private static readonly IntPtr NativeFieldInfoPtr_data;

			// Token: 0x0400048F RID: 1167
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000490 RID: 1168
			private static readonly IntPtr NativeMethodInfoPtr__LogInWithAsync_b__0_Internal_Task_Task_1_IObjectState_0;

			// Token: 0x04000491 RID: 1169
			private static readonly IntPtr NativeMethodInfoPtr__LogInWithAsync_b__1_Internal_ParseUser_Task_0;
		}

		// Token: 0x020000B0 RID: 176
		[ObfuscatedName("Parse.ParseUser/<>c__DisplayClass74_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedStauCacaUnique : Object
		{
			// Token: 0x06000659 RID: 1625 RVA: 0x000233EC File Offset: 0x000215EC
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedStauCacaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedStauCacaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedStauCacaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600065A RID: 1626 RVA: 0x00023438 File Offset: 0x00021638
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017392, XrefRangeEnd = 1017400, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<ParseUser> _LogInWithAsync_b__0(Task<IDictionary<string, Object>> authData)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(authData);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseUser.ObjectCompilerGeneratedNPrivateSealedStauCacaUnique.NativeMethodInfoPtr__LogInWithAsync_b__0_Internal_Task_1_ParseUser_Task_1_IDictionary_2_String_Object_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseUser>>(intPtr3) : null;
				}
			}

			// Token: 0x0600065B RID: 1627 RVA: 0x000234A8 File Offset: 0x000216A8
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedStauCacaUnique()
			{
				Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedStauCacaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseUser>.NativeClassPtr, "<>c__DisplayClass74_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedStauCacaUnique>.NativeClassPtr);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedStauCacaUnique.NativeFieldInfoPtr_authType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedStauCacaUnique>.NativeClassPtr, "authType");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedStauCacaUnique.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedStauCacaUnique>.NativeClassPtr, "cancellationToken");
				ParseUser.ObjectCompilerGeneratedNPrivateSealedStauCacaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedStauCacaUnique>.NativeClassPtr, 100664094);
				ParseUser.ObjectCompilerGeneratedNPrivateSealedStauCacaUnique.NativeMethodInfoPtr__LogInWithAsync_b__0_Internal_Task_1_ParseUser_Task_1_IDictionary_2_String_Object_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseUser.ObjectCompilerGeneratedNPrivateSealedStauCacaUnique>.NativeClassPtr, 100664095);
			}

			// Token: 0x0600065C RID: 1628 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedStauCacaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x1700019E RID: 414
			// (get) Token: 0x0600065D RID: 1629 RVA: 0x00023524 File Offset: 0x00021724
			// (set) Token: 0x0600065E RID: 1630 RVA: 0x0002354D File Offset: 0x0002174D
			public unsafe string authType
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedStauCacaUnique.NativeFieldInfoPtr_authType);
					return IL2CPP.Il2CppStringToManaged(*intPtr);
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedStauCacaUnique.NativeFieldInfoPtr_authType), IL2CPP.ManagedStringToIl2Cpp(value));
				}
			}

			// Token: 0x1700019F RID: 415
			// (get) Token: 0x0600065F RID: 1631 RVA: 0x00023574 File Offset: 0x00021774
			// (set) Token: 0x06000660 RID: 1632 RVA: 0x000235A6 File Offset: 0x000217A6
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedStauCacaUnique.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseUser.ObjectCompilerGeneratedNPrivateSealedStauCacaUnique.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x04000492 RID: 1170
			private static readonly IntPtr NativeFieldInfoPtr_authType;

			// Token: 0x04000493 RID: 1171
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x04000494 RID: 1172
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000495 RID: 1173
			private static readonly IntPtr NativeMethodInfoPtr__LogInWithAsync_b__0_Internal_Task_1_ParseUser_Task_1_IDictionary_2_String_Object_0;
		}
	}
}
