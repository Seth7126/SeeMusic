using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace UnityEngine.Analytics
{
	// Token: 0x0200003F RID: 63
	public static class AnalyticsSessionInfo : Object
	{
		// Token: 0x060000E2 RID: 226 RVA: 0x000035AC File Offset: 0x000017AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181874, XrefRangeEnd = 1181876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CallSessionStateChanged(AnalyticsSessionState sessionState, long sessionId, long sessionElapsedTime, bool sessionChanged)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref sessionState;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sessionId;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sessionElapsedTime;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sessionChanged;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsSessionInfo.NativeMethodInfoPtr_CallSessionStateChanged_Internal_Static_Void_AnalyticsSessionState_Int64_Int64_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x0000362C File Offset: 0x0000182C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181876, XrefRangeEnd = 1181878, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void CallIdentityTokenChanged(string token)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(token);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsSessionInfo.NativeMethodInfoPtr_CallIdentityTokenChanged_Internal_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00003678 File Offset: 0x00001878
		// Note: this type is marked as 'beforefieldinit'.
		static AnalyticsSessionInfo()
		{
			Il2CppClassPointerStore<AnalyticsSessionInfo>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UnityAnalyticsModule.dll", "UnityEngine.Analytics", "AnalyticsSessionInfo");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<AnalyticsSessionInfo>.NativeClassPtr);
			AnalyticsSessionInfo.NativeFieldInfoPtr_sessionStateChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsSessionInfo>.NativeClassPtr, "sessionStateChanged");
			AnalyticsSessionInfo.NativeFieldInfoPtr_identityTokenChanged = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<AnalyticsSessionInfo>.NativeClassPtr, "identityTokenChanged");
			AnalyticsSessionInfo.NativeMethodInfoPtr_CallSessionStateChanged_Internal_Static_Void_AnalyticsSessionState_Int64_Int64_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsSessionInfo>.NativeClassPtr, 100663303);
			AnalyticsSessionInfo.NativeMethodInfoPtr_CallIdentityTokenChanged_Internal_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsSessionInfo>.NativeClassPtr, 100663304);
			AnalyticsSessionInfo.get_sessionStateDelegateField = IL2CPP.ResolveICall<AnalyticsSessionInfo.get_sessionStateDelegate>("UnityEngine.Analytics.AnalyticsSessionInfo::get_sessionState");
			AnalyticsSessionInfo.get_sessionIdDelegateField = IL2CPP.ResolveICall<AnalyticsSessionInfo.get_sessionIdDelegate>("UnityEngine.Analytics.AnalyticsSessionInfo::get_sessionId");
			AnalyticsSessionInfo.get_sessionCountDelegateField = IL2CPP.ResolveICall<AnalyticsSessionInfo.get_sessionCountDelegate>("UnityEngine.Analytics.AnalyticsSessionInfo::get_sessionCount");
			AnalyticsSessionInfo.get_sessionElapsedTimeDelegateField = IL2CPP.ResolveICall<AnalyticsSessionInfo.get_sessionElapsedTimeDelegate>("UnityEngine.Analytics.AnalyticsSessionInfo::get_sessionElapsedTime");
			AnalyticsSessionInfo.get_sessionFirstRunDelegateField = IL2CPP.ResolveICall<AnalyticsSessionInfo.get_sessionFirstRunDelegate>("UnityEngine.Analytics.AnalyticsSessionInfo::get_sessionFirstRun");
			AnalyticsSessionInfo.get_userIdDelegateField = IL2CPP.ResolveICall<AnalyticsSessionInfo.get_userIdDelegate>("UnityEngine.Analytics.AnalyticsSessionInfo::get_userId");
			AnalyticsSessionInfo.get_identityTokenInternalDelegateField = IL2CPP.ResolveICall<AnalyticsSessionInfo.get_identityTokenInternalDelegate>("UnityEngine.Analytics.AnalyticsSessionInfo::get_identityTokenInternal");
			AnalyticsSessionInfo.get_customUserIdInternalDelegateField = IL2CPP.ResolveICall<AnalyticsSessionInfo.get_customUserIdInternalDelegate>("UnityEngine.Analytics.AnalyticsSessionInfo::get_customUserIdInternal");
			AnalyticsSessionInfo.set_customUserIdInternalDelegateField = IL2CPP.ResolveICall<AnalyticsSessionInfo.set_customUserIdInternalDelegate>("UnityEngine.Analytics.AnalyticsSessionInfo::set_customUserIdInternal");
			AnalyticsSessionInfo.get_customDeviceIdInternalDelegateField = IL2CPP.ResolveICall<AnalyticsSessionInfo.get_customDeviceIdInternalDelegate>("UnityEngine.Analytics.AnalyticsSessionInfo::get_customDeviceIdInternal");
			AnalyticsSessionInfo.set_customDeviceIdInternalDelegateField = IL2CPP.ResolveICall<AnalyticsSessionInfo.set_customDeviceIdInternalDelegate>("UnityEngine.Analytics.AnalyticsSessionInfo::set_customDeviceIdInternal");
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x000022B2 File Offset: 0x000004B2
		public AnalyticsSessionInfo(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x000037A0 File Offset: 0x000019A0
		// (set) Token: 0x060000E7 RID: 231 RVA: 0x000037CB File Offset: 0x000019CB
		public unsafe static AnalyticsSessionInfo.SessionStateChanged sessionStateChanged
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AnalyticsSessionInfo.NativeFieldInfoPtr_sessionStateChanged, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsSessionInfo.SessionStateChanged>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AnalyticsSessionInfo.NativeFieldInfoPtr_sessionStateChanged, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x000037E0 File Offset: 0x000019E0
		// (set) Token: 0x060000E9 RID: 233 RVA: 0x0000380B File Offset: 0x00001A0B
		public unsafe static AnalyticsSessionInfo.IdentityTokenChanged identityTokenChanged
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(AnalyticsSessionInfo.NativeFieldInfoPtr_identityTokenChanged, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<AnalyticsSessionInfo.IdentityTokenChanged>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(AnalyticsSessionInfo.NativeFieldInfoPtr_identityTokenChanged, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0000237C File Offset: 0x0000057C
		public static void add_sessionStateChanged(AnalyticsSessionInfo.SessionStateChanged value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0000237C File Offset: 0x0000057C
		public static void remove_sessionStateChanged(AnalyticsSessionInfo.SessionStateChanged value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x060000EC RID: 236 RVA: 0x00003820 File Offset: 0x00001A20
		public static AnalyticsSessionState sessionState
		{
			get
			{
				return AnalyticsSessionInfo.get_sessionStateDelegateField();
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x060000ED RID: 237 RVA: 0x0000382C File Offset: 0x00001A2C
		public static long sessionId
		{
			get
			{
				return AnalyticsSessionInfo.get_sessionIdDelegateField();
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00003838 File Offset: 0x00001A38
		public static long sessionCount
		{
			get
			{
				return AnalyticsSessionInfo.get_sessionCountDelegateField();
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00003844 File Offset: 0x00001A44
		public static long sessionElapsedTime
		{
			get
			{
				return AnalyticsSessionInfo.get_sessionElapsedTimeDelegateField();
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x00003850 File Offset: 0x00001A50
		public static bool sessionFirstRun
		{
			get
			{
				return AnalyticsSessionInfo.get_sessionFirstRunDelegateField();
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x060000F1 RID: 241 RVA: 0x0000385C File Offset: 0x00001A5C
		public static string userId
		{
			get
			{
				IntPtr intPtr = AnalyticsSessionInfo.get_userIdDelegateField();
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x00003880 File Offset: 0x00001A80
		// (set) Token: 0x060000F3 RID: 243 RVA: 0x000038A8 File Offset: 0x00001AA8
		public static string customUserId
		{
			get
			{
				bool flag = !Analytics.IsInitialized();
				string text;
				if (flag)
				{
					text = null;
				}
				else
				{
					text = AnalyticsSessionInfo.customUserIdInternal;
				}
				return text;
			}
			set
			{
				bool flag = Analytics.IsInitialized();
				if (flag)
				{
					AnalyticsSessionInfo.customUserIdInternal = value;
				}
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x000038C8 File Offset: 0x00001AC8
		// (set) Token: 0x060000F5 RID: 245 RVA: 0x000038F0 File Offset: 0x00001AF0
		public static string customDeviceId
		{
			get
			{
				bool flag = !Analytics.IsInitialized();
				string text;
				if (flag)
				{
					text = null;
				}
				else
				{
					text = AnalyticsSessionInfo.customDeviceIdInternal;
				}
				return text;
			}
			set
			{
				bool flag = Analytics.IsInitialized();
				if (flag)
				{
					AnalyticsSessionInfo.customDeviceIdInternal = value;
				}
			}
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x0000237C File Offset: 0x0000057C
		public static void add_identityTokenChanged(AnalyticsSessionInfo.IdentityTokenChanged value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0000237C File Offset: 0x0000057C
		public static void remove_identityTokenChanged(AnalyticsSessionInfo.IdentityTokenChanged value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x00003910 File Offset: 0x00001B10
		public static string identityToken
		{
			get
			{
				bool flag = !Analytics.IsInitialized();
				string text;
				if (flag)
				{
					text = null;
				}
				else
				{
					text = AnalyticsSessionInfo.identityTokenInternal;
				}
				return text;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x00003938 File Offset: 0x00001B38
		public static string identityTokenInternal
		{
			get
			{
				IntPtr intPtr = AnalyticsSessionInfo.get_identityTokenInternalDelegateField();
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x060000FA RID: 250 RVA: 0x0000395C File Offset: 0x00001B5C
		// (set) Token: 0x060000FB RID: 251 RVA: 0x00003980 File Offset: 0x00001B80
		public static string customUserIdInternal
		{
			get
			{
				IntPtr intPtr = AnalyticsSessionInfo.get_customUserIdInternalDelegateField();
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				AnalyticsSessionInfo.set_customUserIdInternalDelegateField(IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x060000FC RID: 252 RVA: 0x00003998 File Offset: 0x00001B98
		// (set) Token: 0x060000FD RID: 253 RVA: 0x000039BC File Offset: 0x00001BBC
		public static string customDeviceIdInternal
		{
			get
			{
				IntPtr intPtr = AnalyticsSessionInfo.get_customDeviceIdInternalDelegateField();
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				AnalyticsSessionInfo.set_customDeviceIdInternalDelegateField(IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x04000053 RID: 83
		private static readonly IntPtr NativeFieldInfoPtr_sessionStateChanged;

		// Token: 0x04000054 RID: 84
		private static readonly IntPtr NativeFieldInfoPtr_identityTokenChanged;

		// Token: 0x04000055 RID: 85
		private static readonly IntPtr NativeMethodInfoPtr_CallSessionStateChanged_Internal_Static_Void_AnalyticsSessionState_Int64_Int64_Boolean_0;

		// Token: 0x04000056 RID: 86
		private static readonly IntPtr NativeMethodInfoPtr_CallIdentityTokenChanged_Internal_Static_Void_String_0;

		// Token: 0x04000057 RID: 87
		private static readonly AnalyticsSessionInfo.get_sessionStateDelegate get_sessionStateDelegateField;

		// Token: 0x04000058 RID: 88
		private static readonly AnalyticsSessionInfo.get_sessionIdDelegate get_sessionIdDelegateField;

		// Token: 0x04000059 RID: 89
		private static readonly AnalyticsSessionInfo.get_sessionCountDelegate get_sessionCountDelegateField;

		// Token: 0x0400005A RID: 90
		private static readonly AnalyticsSessionInfo.get_sessionElapsedTimeDelegate get_sessionElapsedTimeDelegateField;

		// Token: 0x0400005B RID: 91
		private static readonly AnalyticsSessionInfo.get_sessionFirstRunDelegate get_sessionFirstRunDelegateField;

		// Token: 0x0400005C RID: 92
		private static readonly AnalyticsSessionInfo.get_userIdDelegate get_userIdDelegateField;

		// Token: 0x0400005D RID: 93
		private static readonly AnalyticsSessionInfo.get_identityTokenInternalDelegate get_identityTokenInternalDelegateField;

		// Token: 0x0400005E RID: 94
		private static readonly AnalyticsSessionInfo.get_customUserIdInternalDelegate get_customUserIdInternalDelegateField;

		// Token: 0x0400005F RID: 95
		private static readonly AnalyticsSessionInfo.set_customUserIdInternalDelegate set_customUserIdInternalDelegateField;

		// Token: 0x04000060 RID: 96
		private static readonly AnalyticsSessionInfo.get_customDeviceIdInternalDelegate get_customDeviceIdInternalDelegateField;

		// Token: 0x04000061 RID: 97
		private static readonly AnalyticsSessionInfo.set_customDeviceIdInternalDelegate set_customDeviceIdInternalDelegateField;

		// Token: 0x02000040 RID: 64
		public sealed class SessionStateChanged : MulticastDelegate
		{
			// Token: 0x060000FE RID: 254 RVA: 0x000039D4 File Offset: 0x00001BD4
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1181868, XrefRangeEnd = 1181874, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe SessionStateChanged(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AnalyticsSessionInfo.SessionStateChanged>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsSessionInfo.SessionStateChanged.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x060000FF RID: 255 RVA: 0x00003A4C File Offset: 0x00001C4C
			[CallerCount(0)]
			public unsafe void Invoke(AnalyticsSessionState sessionState, long sessionId, long sessionElapsedTime, bool sessionChanged)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref sessionState;
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sessionId;
				ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sessionElapsedTime;
				ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref sessionChanged;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsSessionInfo.SessionStateChanged.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_AnalyticsSessionState_Int64_Int64_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000100 RID: 256 RVA: 0x00003AD9 File Offset: 0x00001CD9
			// Note: this type is marked as 'beforefieldinit'.
			static SessionStateChanged()
			{
				Il2CppClassPointerStore<AnalyticsSessionInfo.SessionStateChanged>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AnalyticsSessionInfo>.NativeClassPtr, "SessionStateChanged");
				AnalyticsSessionInfo.SessionStateChanged.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsSessionInfo.SessionStateChanged>.NativeClassPtr, 100663305);
				AnalyticsSessionInfo.SessionStateChanged.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_AnalyticsSessionState_Int64_Int64_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsSessionInfo.SessionStateChanged>.NativeClassPtr, 100663306);
			}

			// Token: 0x06000101 RID: 257 RVA: 0x00002798 File Offset: 0x00000998
			public SessionStateChanged(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000102 RID: 258 RVA: 0x00003B17 File Offset: 0x00001D17
			public static implicit operator AnalyticsSessionInfo.SessionStateChanged(Action<AnalyticsSessionState, long, long, bool> A_0)
			{
				return DelegateSupport.ConvertDelegate<AnalyticsSessionInfo.SessionStateChanged>(A_0);
			}

			// Token: 0x06000103 RID: 259 RVA: 0x00003B1F File Offset: 0x00001D1F
			public static AnalyticsSessionInfo.SessionStateChanged operator +(AnalyticsSessionInfo.SessionStateChanged A_0, AnalyticsSessionInfo.SessionStateChanged A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<AnalyticsSessionInfo.SessionStateChanged>();
			}

			// Token: 0x06000104 RID: 260 RVA: 0x00003B2D File Offset: 0x00001D2D
			public static AnalyticsSessionInfo.SessionStateChanged operator -(AnalyticsSessionInfo.SessionStateChanged A_0, AnalyticsSessionInfo.SessionStateChanged A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<AnalyticsSessionInfo.SessionStateChanged>();
				}
				return delegate2;
			}

			// Token: 0x04000062 RID: 98
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000063 RID: 99
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_AnalyticsSessionState_Int64_Int64_Boolean_0;
		}

		// Token: 0x02000041 RID: 65
		public sealed class IdentityTokenChanged : MulticastDelegate
		{
			// Token: 0x06000105 RID: 261 RVA: 0x00003B40 File Offset: 0x00001D40
			[CallerCount(34)]
			[CachedScanResults(RefRangeStart = 540972, RefRangeEnd = 541006, XrefRangeStart = 540972, XrefRangeEnd = 541006, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe IdentityTokenChanged(Object @object, IntPtr method)
				: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<AnalyticsSessionInfo.IdentityTokenChanged>.NativeClassPtr))
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(@object);
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref method;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsSessionInfo.IdentityTokenChanged.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}

			// Token: 0x06000106 RID: 262 RVA: 0x00003BB8 File Offset: 0x00001DB8
			[CallerCount(0)]
			public unsafe void Invoke(string token)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(token);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(AnalyticsSessionInfo.IdentityTokenChanged.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_String_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x06000107 RID: 263 RVA: 0x00003C11 File Offset: 0x00001E11
			// Note: this type is marked as 'beforefieldinit'.
			static IdentityTokenChanged()
			{
				Il2CppClassPointerStore<AnalyticsSessionInfo.IdentityTokenChanged>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<AnalyticsSessionInfo>.NativeClassPtr, "IdentityTokenChanged");
				AnalyticsSessionInfo.IdentityTokenChanged.NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsSessionInfo.IdentityTokenChanged>.NativeClassPtr, 100663307);
				AnalyticsSessionInfo.IdentityTokenChanged.NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<AnalyticsSessionInfo.IdentityTokenChanged>.NativeClassPtr, 100663308);
			}

			// Token: 0x06000108 RID: 264 RVA: 0x00002798 File Offset: 0x00000998
			public IdentityTokenChanged(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x06000109 RID: 265 RVA: 0x00003C4F File Offset: 0x00001E4F
			public static implicit operator AnalyticsSessionInfo.IdentityTokenChanged(Action<string> A_0)
			{
				return DelegateSupport.ConvertDelegate<AnalyticsSessionInfo.IdentityTokenChanged>(A_0);
			}

			// Token: 0x0600010A RID: 266 RVA: 0x00003C57 File Offset: 0x00001E57
			public static AnalyticsSessionInfo.IdentityTokenChanged operator +(AnalyticsSessionInfo.IdentityTokenChanged A_0, AnalyticsSessionInfo.IdentityTokenChanged A_1)
			{
				return Delegate.Combine(A_0, A_1).Cast<AnalyticsSessionInfo.IdentityTokenChanged>();
			}

			// Token: 0x0600010B RID: 267 RVA: 0x00003C65 File Offset: 0x00001E65
			public static AnalyticsSessionInfo.IdentityTokenChanged operator -(AnalyticsSessionInfo.IdentityTokenChanged A_0, AnalyticsSessionInfo.IdentityTokenChanged A_1)
			{
				Delegate delegate2;
				Delegate @delegate = (delegate2 = Delegate.Remove(A_0, A_1));
				if (@delegate != null)
				{
					delegate2 = @delegate.Cast<AnalyticsSessionInfo.IdentityTokenChanged>();
				}
				return delegate2;
			}

			// Token: 0x04000064 RID: 100
			private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_Object_IntPtr_0;

			// Token: 0x04000065 RID: 101
			private static readonly IntPtr NativeMethodInfoPtr_Invoke_Public_Virtual_New_Void_String_0;
		}

		// Token: 0x02000042 RID: 66
		// (Invoke) Token: 0x0600010D RID: 269
		private delegate AnalyticsSessionState get_sessionStateDelegate();

		// Token: 0x02000043 RID: 67
		// (Invoke) Token: 0x0600010F RID: 271
		private delegate long get_sessionIdDelegate();

		// Token: 0x02000044 RID: 68
		// (Invoke) Token: 0x06000111 RID: 273
		private delegate long get_sessionCountDelegate();

		// Token: 0x02000045 RID: 69
		// (Invoke) Token: 0x06000113 RID: 275
		private delegate long get_sessionElapsedTimeDelegate();

		// Token: 0x02000046 RID: 70
		// (Invoke) Token: 0x06000115 RID: 277
		private delegate bool get_sessionFirstRunDelegate();

		// Token: 0x02000047 RID: 71
		// (Invoke) Token: 0x06000117 RID: 279
		private delegate IntPtr get_userIdDelegate();

		// Token: 0x02000048 RID: 72
		// (Invoke) Token: 0x06000119 RID: 281
		private delegate IntPtr get_identityTokenInternalDelegate();

		// Token: 0x02000049 RID: 73
		// (Invoke) Token: 0x0600011B RID: 283
		private delegate IntPtr get_customUserIdInternalDelegate();

		// Token: 0x0200004A RID: 74
		// (Invoke) Token: 0x0600011D RID: 285
		private delegate void set_customUserIdInternalDelegate(IntPtr value);

		// Token: 0x0200004B RID: 75
		// (Invoke) Token: 0x0600011F RID: 287
		private delegate IntPtr get_customDeviceIdInternalDelegate();

		// Token: 0x0200004C RID: 76
		// (Invoke) Token: 0x06000121 RID: 289
		private delegate void set_customDeviceIdInternalDelegate(IntPtr value);
	}
}
