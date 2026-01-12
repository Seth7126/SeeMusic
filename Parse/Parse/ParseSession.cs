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
	// Token: 0x0200009C RID: 156
	public class ParseSession : ParseObject
	{
		// Token: 0x06000566 RID: 1382 RVA: 0x0001E9A0 File Offset: 0x0001CBA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016951, XrefRangeEnd = 1016958, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override bool IsKeyMutable(string key)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ParseSession.NativeMethodInfoPtr_IsKeyMutable_Protected_Virtual_Boolean_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000567 RID: 1383 RVA: 0x0001EA14 File Offset: 0x0001CC14
		public unsafe string SessionToken
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016958, XrefRangeEnd = 1016963, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseSession.NativeMethodInfoPtr_get_SessionToken_Public_get_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x0001EA60 File Offset: 0x0001CC60
		public unsafe static ParseQuery<ParseSession> Query
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016963, XrefRangeEnd = 1016969, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseSession.NativeMethodInfoPtr_get_Query_Public_Static_get_ParseQuery_1_ParseSession_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseQuery<ParseSession>>(intPtr3) : null;
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000569 RID: 1385 RVA: 0x0001EAA8 File Offset: 0x0001CCA8
		public unsafe static IParseSessionController SessionController
		{
			[CallerCount(7)]
			[CachedScanResults(RefRangeStart = 1016977, RefRangeEnd = 1016984, XrefRangeStart = 1016969, XrefRangeEnd = 1016977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseSession.NativeMethodInfoPtr_get_SessionController_Internal_Static_get_IParseSessionController_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<IParseSessionController>(intPtr3) : null;
			}
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x0001EAF0 File Offset: 0x0001CCF0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016984, XrefRangeEnd = 1017013, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<ParseSession> GetCurrentSessionAsync()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseSession.NativeMethodInfoPtr_GetCurrentSessionAsync_Public_Static_Task_1_ParseSession_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseSession>>(intPtr3) : null;
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x0001EB38 File Offset: 0x0001CD38
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017013, XrefRangeEnd = 1017035, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<ParseSession> GetCurrentSessionAsync(CancellationToken cancellationToken)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseSession.NativeMethodInfoPtr_GetCurrentSessionAsync_Public_Static_Task_1_ParseSession_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseSession>>(intPtr3) : null;
			}
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x0001EB9C File Offset: 0x0001CD9C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017035, XrefRangeEnd = 1017049, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task RevokeAsync(string sessionToken, CancellationToken cancellationToken)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseSession.NativeMethodInfoPtr_RevokeAsync_Internal_Static_Task_String_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task>(intPtr3) : null;
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x0001EC18 File Offset: 0x0001CE18
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1017122, RefRangeEnd = 1017123, XrefRangeStart = 1017049, XrefRangeEnd = 1017122, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Task<string> UpgradeToRevocableSessionAsync(string sessionToken, CancellationToken cancellationToken)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(sessionToken);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(cancellationToken));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseSession.NativeMethodInfoPtr_UpgradeToRevocableSessionAsync_Internal_Static_Task_1_String_String_CancellationToken_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<string>>(intPtr3) : null;
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x0001EC94 File Offset: 0x0001CE94
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1017123, XrefRangeEnd = 1017131, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ParseSession()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseSession>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseSession.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x0001ECE0 File Offset: 0x0001CEE0
		// Note: this type is marked as 'beforefieldinit'.
		static ParseSession()
		{
			Il2CppClassPointerStore<ParseSession>.NativeClassPtr = IL2CPP.GetIl2CppClass("Parse.dll", "Parse", "ParseSession");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseSession>.NativeClassPtr);
			ParseSession.NativeFieldInfoPtr_readOnlyKeys = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseSession>.NativeClassPtr, "readOnlyKeys");
			ParseSession.NativeMethodInfoPtr_IsKeyMutable_Protected_Virtual_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseSession>.NativeClassPtr, 100663973);
			ParseSession.NativeMethodInfoPtr_get_SessionToken_Public_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseSession>.NativeClassPtr, 100663974);
			ParseSession.NativeMethodInfoPtr_get_Query_Public_Static_get_ParseQuery_1_ParseSession_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseSession>.NativeClassPtr, 100663975);
			ParseSession.NativeMethodInfoPtr_get_SessionController_Internal_Static_get_IParseSessionController_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseSession>.NativeClassPtr, 100663976);
			ParseSession.NativeMethodInfoPtr_GetCurrentSessionAsync_Public_Static_Task_1_ParseSession_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseSession>.NativeClassPtr, 100663977);
			ParseSession.NativeMethodInfoPtr_GetCurrentSessionAsync_Public_Static_Task_1_ParseSession_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseSession>.NativeClassPtr, 100663978);
			ParseSession.NativeMethodInfoPtr_RevokeAsync_Internal_Static_Task_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseSession>.NativeClassPtr, 100663979);
			ParseSession.NativeMethodInfoPtr_UpgradeToRevocableSessionAsync_Internal_Static_Task_1_String_String_CancellationToken_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseSession>.NativeClassPtr, 100663980);
			ParseSession.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseSession>.NativeClassPtr, 100663981);
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x0000C4AC File Offset: 0x0000A6AC
		public ParseSession(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x0001EDD8 File Offset: 0x0001CFD8
		// (set) Token: 0x06000572 RID: 1394 RVA: 0x0001EE03 File Offset: 0x0001D003
		public unsafe static HashSet<string> readOnlyKeys
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ParseSession.NativeFieldInfoPtr_readOnlyKeys, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<HashSet<string>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ParseSession.NativeFieldInfoPtr_readOnlyKeys, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x040003F2 RID: 1010
		private static readonly IntPtr NativeFieldInfoPtr_readOnlyKeys;

		// Token: 0x040003F3 RID: 1011
		private static readonly IntPtr NativeMethodInfoPtr_IsKeyMutable_Protected_Virtual_Boolean_String_0;

		// Token: 0x040003F4 RID: 1012
		private static readonly IntPtr NativeMethodInfoPtr_get_SessionToken_Public_get_String_0;

		// Token: 0x040003F5 RID: 1013
		private static readonly IntPtr NativeMethodInfoPtr_get_Query_Public_Static_get_ParseQuery_1_ParseSession_0;

		// Token: 0x040003F6 RID: 1014
		private static readonly IntPtr NativeMethodInfoPtr_get_SessionController_Internal_Static_get_IParseSessionController_0;

		// Token: 0x040003F7 RID: 1015
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentSessionAsync_Public_Static_Task_1_ParseSession_0;

		// Token: 0x040003F8 RID: 1016
		private static readonly IntPtr NativeMethodInfoPtr_GetCurrentSessionAsync_Public_Static_Task_1_ParseSession_CancellationToken_0;

		// Token: 0x040003F9 RID: 1017
		private static readonly IntPtr NativeMethodInfoPtr_RevokeAsync_Internal_Static_Task_String_CancellationToken_0;

		// Token: 0x040003FA RID: 1018
		private static readonly IntPtr NativeMethodInfoPtr_UpgradeToRevocableSessionAsync_Internal_Static_Task_1_String_String_CancellationToken_0;

		// Token: 0x040003FB RID: 1019
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

		// Token: 0x0200009D RID: 157
		[ObfuscatedName("Parse.ParseSession/<>c__DisplayClass9_0")]
		public sealed class ObjectCompilerGeneratedNPrivateSealedCacaUnique : Object
		{
			// Token: 0x06000573 RID: 1395 RVA: 0x0001EE18 File Offset: 0x0001D018
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedCacaUnique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseSession.ObjectCompilerGeneratedNPrivateSealedCacaUnique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseSession.ObjectCompilerGeneratedNPrivateSealedCacaUnique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000574 RID: 1396 RVA: 0x0001EE64 File Offset: 0x0001D064
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016830, XrefRangeEnd = 1016922, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe Task<ParseSession> _GetCurrentSessionAsync_b__0(Task<ParseUser> t1)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t1);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseSession.ObjectCompilerGeneratedNPrivateSealedCacaUnique.NativeMethodInfoPtr__GetCurrentSessionAsync_b__0_Internal_Task_1_ParseSession_Task_1_ParseUser_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<Task<ParseSession>>(intPtr3) : null;
				}
			}

			// Token: 0x06000575 RID: 1397 RVA: 0x0001EED4 File Offset: 0x0001D0D4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedCacaUnique()
			{
				Il2CppClassPointerStore<ParseSession.ObjectCompilerGeneratedNPrivateSealedCacaUnique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseSession>.NativeClassPtr, "<>c__DisplayClass9_0");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseSession.ObjectCompilerGeneratedNPrivateSealedCacaUnique>.NativeClassPtr);
				ParseSession.ObjectCompilerGeneratedNPrivateSealedCacaUnique.NativeFieldInfoPtr_cancellationToken = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseSession.ObjectCompilerGeneratedNPrivateSealedCacaUnique>.NativeClassPtr, "cancellationToken");
				ParseSession.ObjectCompilerGeneratedNPrivateSealedCacaUnique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseSession.ObjectCompilerGeneratedNPrivateSealedCacaUnique>.NativeClassPtr, 100663983);
				ParseSession.ObjectCompilerGeneratedNPrivateSealedCacaUnique.NativeMethodInfoPtr__GetCurrentSessionAsync_b__0_Internal_Task_1_ParseSession_Task_1_ParseUser_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseSession.ObjectCompilerGeneratedNPrivateSealedCacaUnique>.NativeClassPtr, 100663984);
			}

			// Token: 0x06000576 RID: 1398 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedCacaUnique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000167 RID: 359
			// (get) Token: 0x06000577 RID: 1399 RVA: 0x0001EF3C File Offset: 0x0001D13C
			// (set) Token: 0x06000578 RID: 1400 RVA: 0x0001EF6E File Offset: 0x0001D16E
			public CancellationToken cancellationToken
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseSession.ObjectCompilerGeneratedNPrivateSealedCacaUnique.NativeFieldInfoPtr_cancellationToken);
					return new CancellationToken(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, intPtr));
				}
				set
				{
					cpblk(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ParseSession.ObjectCompilerGeneratedNPrivateSealedCacaUnique.NativeFieldInfoPtr_cancellationToken), IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtr(value)), IL2CPP.il2cpp_class_value_size(Il2CppClassPointerStore<CancellationToken>.NativeClassPtr, (UIntPtr)0));
				}
			}

			// Token: 0x040003FC RID: 1020
			private static readonly IntPtr NativeFieldInfoPtr_cancellationToken;

			// Token: 0x040003FD RID: 1021
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x040003FE RID: 1022
			private static readonly IntPtr NativeMethodInfoPtr__GetCurrentSessionAsync_b__0_Internal_Task_1_ParseSession_Task_1_ParseUser_0;
		}

		// Token: 0x0200009E RID: 158
		[ObfuscatedName("Parse.ParseSession/<>c")]
		[Serializable]
		public sealed class ObjectCompilerGeneratedNPrivateSealedObFu2Ta1IOPaStFu2Unique : Object
		{
			// Token: 0x06000579 RID: 1401 RVA: 0x0001EFA4 File Offset: 0x0001D1A4
			[CallerCount(2066)]
			[CachedScanResults(RefRangeStart = 322, RefRangeEnd = 2388, XrefRangeStart = 322, XrefRangeEnd = 2388, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ObjectCompilerGeneratedNPrivateSealedObFu2Ta1IOPaStFu2Unique()
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ParseSession.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1IOPaStFu2Unique>.NativeClassPtr))
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseSession.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1IOPaStFu2Unique.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x0600057A RID: 1402 RVA: 0x0001EFF0 File Offset: 0x0001D1F0
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016922, XrefRangeEnd = 1016934, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe ParseSession _GetCurrentSessionAsync_b__9_1(Task<IObjectState> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseSession.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1IOPaStFu2Unique.NativeMethodInfoPtr__GetCurrentSessionAsync_b__9_1_Internal_ParseSession_Task_1_IObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					IntPtr intPtr3 = intPtr;
					return (intPtr3 != 0) ? Il2CppObjectPool.Get<ParseSession>(intPtr3) : null;
				}
			}

			// Token: 0x0600057B RID: 1403 RVA: 0x0001F060 File Offset: 0x0001D260
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1016934, XrefRangeEnd = 1016951, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe string _UpgradeToRevocableSessionAsync_b__11_0(Task<IObjectState> t)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(t);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ParseSession.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1IOPaStFu2Unique.NativeMethodInfoPtr__UpgradeToRevocableSessionAsync_b__11_0_Internal_String_Task_1_IObjectState_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return IL2CPP.Il2CppStringToManaged(intPtr);
				}
			}

			// Token: 0x0600057C RID: 1404 RVA: 0x0001F0C4 File Offset: 0x0001D2C4
			// Note: this type is marked as 'beforefieldinit'.
			static ObjectCompilerGeneratedNPrivateSealedObFu2Ta1IOPaStFu2Unique()
			{
				Il2CppClassPointerStore<ParseSession.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1IOPaStFu2Unique>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<ParseSession>.NativeClassPtr, "<>c");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ParseSession.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1IOPaStFu2Unique>.NativeClassPtr);
				ParseSession.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1IOPaStFu2Unique.NativeFieldInfoPtr___9 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseSession.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1IOPaStFu2Unique>.NativeClassPtr, "<>9");
				ParseSession.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1IOPaStFu2Unique.NativeFieldInfoPtr___9__9_1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseSession.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1IOPaStFu2Unique>.NativeClassPtr, "<>9__9_1");
				ParseSession.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1IOPaStFu2Unique.NativeFieldInfoPtr___9__11_0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ParseSession.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1IOPaStFu2Unique>.NativeClassPtr, "<>9__11_0");
				ParseSession.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1IOPaStFu2Unique.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseSession.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1IOPaStFu2Unique>.NativeClassPtr, 100663986);
				ParseSession.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1IOPaStFu2Unique.NativeMethodInfoPtr__GetCurrentSessionAsync_b__9_1_Internal_ParseSession_Task_1_IObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseSession.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1IOPaStFu2Unique>.NativeClassPtr, 100663987);
				ParseSession.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1IOPaStFu2Unique.NativeMethodInfoPtr__UpgradeToRevocableSessionAsync_b__11_0_Internal_String_Task_1_IObjectState_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ParseSession.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1IOPaStFu2Unique>.NativeClassPtr, 100663988);
			}

			// Token: 0x0600057D RID: 1405 RVA: 0x00002409 File Offset: 0x00000609
			public ObjectCompilerGeneratedNPrivateSealedObFu2Ta1IOPaStFu2Unique(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x17000168 RID: 360
			// (get) Token: 0x0600057E RID: 1406 RVA: 0x0001F168 File Offset: 0x0001D368
			// (set) Token: 0x0600057F RID: 1407 RVA: 0x0001F193 File Offset: 0x0001D393
			public unsafe static ParseSession.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1IOPaStFu2Unique __9
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseSession.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1IOPaStFu2Unique.NativeFieldInfoPtr___9, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<ParseSession.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1IOPaStFu2Unique>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseSession.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1IOPaStFu2Unique.NativeFieldInfoPtr___9, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000169 RID: 361
			// (get) Token: 0x06000580 RID: 1408 RVA: 0x0001F1A8 File Offset: 0x0001D3A8
			// (set) Token: 0x06000581 RID: 1409 RVA: 0x0001F1D3 File Offset: 0x0001D3D3
			public unsafe static Func<Task<IObjectState>, ParseSession> __9__9_1
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseSession.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1IOPaStFu2Unique.NativeFieldInfoPtr___9__9_1, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<IObjectState>, ParseSession>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseSession.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1IOPaStFu2Unique.NativeFieldInfoPtr___9__9_1, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x1700016A RID: 362
			// (get) Token: 0x06000582 RID: 1410 RVA: 0x0001F1E8 File Offset: 0x0001D3E8
			// (set) Token: 0x06000583 RID: 1411 RVA: 0x0001F213 File Offset: 0x0001D413
			public unsafe static Func<Task<IObjectState>, string> __9__11_0
			{
				get
				{
					IntPtr intPtr;
					IL2CPP.il2cpp_field_static_get_value(ParseSession.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1IOPaStFu2Unique.NativeFieldInfoPtr___9__11_0, (void*)(&intPtr));
					IntPtr intPtr2 = intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<Task<IObjectState>, string>>(intPtr2) : null;
				}
				set
				{
					IL2CPP.il2cpp_field_static_set_value(ParseSession.ObjectCompilerGeneratedNPrivateSealedObFu2Ta1IOPaStFu2Unique.NativeFieldInfoPtr___9__11_0, IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x040003FF RID: 1023
			private static readonly IntPtr NativeFieldInfoPtr___9;

			// Token: 0x04000400 RID: 1024
			private static readonly IntPtr NativeFieldInfoPtr___9__9_1;

			// Token: 0x04000401 RID: 1025
			private static readonly IntPtr NativeFieldInfoPtr___9__11_0;

			// Token: 0x04000402 RID: 1026
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;

			// Token: 0x04000403 RID: 1027
			private static readonly IntPtr NativeMethodInfoPtr__GetCurrentSessionAsync_b__9_1_Internal_ParseSession_Task_1_IObjectState_0;

			// Token: 0x04000404 RID: 1028
			private static readonly IntPtr NativeMethodInfoPtr__UpgradeToRevocableSessionAsync_b__11_0_Internal_String_Task_1_IObjectState_0;
		}
	}
}
