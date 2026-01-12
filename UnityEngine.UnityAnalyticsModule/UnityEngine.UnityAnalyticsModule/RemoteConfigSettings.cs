using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine
{
	// Token: 0x02000012 RID: 18
	public class RemoteConfigSettings : Object
	{
		// Token: 0x06000048 RID: 72 RVA: 0x000027C8 File Offset: 0x000009C8
		[CallerCount(0)]
		public unsafe static void RemoteConfigSettingsUpdated(RemoteConfigSettings rcs, bool wasLastUpdatedFromServer)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(rcs);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref wasLastUpdatedFromServer;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(RemoteConfigSettings.NativeMethodInfoPtr_RemoteConfigSettingsUpdated_Internal_Static_Void_RemoteConfigSettings_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x00002828 File Offset: 0x00000A28
		// Note: this type is marked as 'beforefieldinit'.
		static RemoteConfigSettings()
		{
			Il2CppClassPointerStore<RemoteConfigSettings>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UnityAnalyticsModule.dll", "UnityEngine", "RemoteConfigSettings");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RemoteConfigSettings>.NativeClassPtr);
			RemoteConfigSettings.NativeFieldInfoPtr_m_Ptr = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemoteConfigSettings>.NativeClassPtr, "m_Ptr");
			RemoteConfigSettings.NativeFieldInfoPtr_Updated = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<RemoteConfigSettings>.NativeClassPtr, "Updated");
			RemoteConfigSettings.NativeMethodInfoPtr_RemoteConfigSettingsUpdated_Internal_Static_Void_RemoteConfigSettings_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<RemoteConfigSettings>.NativeClassPtr, 100663302);
			RemoteConfigSettings.Internal_CreateDelegateField = IL2CPP.ResolveICall<RemoteConfigSettings.Internal_CreateDelegate>("UnityEngine.RemoteConfigSettings::Internal_Create");
			RemoteConfigSettings.Internal_DestroyDelegateField = IL2CPP.ResolveICall<RemoteConfigSettings.Internal_DestroyDelegate>("UnityEngine.RemoteConfigSettings::Internal_Destroy");
			RemoteConfigSettings.QueueConfigDelegateField = IL2CPP.ResolveICall<RemoteConfigSettings.QueueConfigDelegate>("UnityEngine.RemoteConfigSettings::QueueConfig");
			RemoteConfigSettings.SendDeviceInfoInConfigRequestDelegateField = IL2CPP.ResolveICall<RemoteConfigSettings.SendDeviceInfoInConfigRequestDelegate>("UnityEngine.RemoteConfigSettings::SendDeviceInfoInConfigRequest");
			RemoteConfigSettings.AddSessionTagDelegateField = IL2CPP.ResolveICall<RemoteConfigSettings.AddSessionTagDelegate>("UnityEngine.RemoteConfigSettings::AddSessionTag");
			RemoteConfigSettings.ForceUpdateDelegateField = IL2CPP.ResolveICall<RemoteConfigSettings.ForceUpdateDelegate>("UnityEngine.RemoteConfigSettings::ForceUpdate");
			RemoteConfigSettings.WasLastUpdatedFromServerDelegateField = IL2CPP.ResolveICall<RemoteConfigSettings.WasLastUpdatedFromServerDelegate>("UnityEngine.RemoteConfigSettings::WasLastUpdatedFromServer");
			RemoteConfigSettings.GetIntDelegateField = IL2CPP.ResolveICall<RemoteConfigSettings.GetIntDelegate>("UnityEngine.RemoteConfigSettings::GetInt");
			RemoteConfigSettings.GetLongDelegateField = IL2CPP.ResolveICall<RemoteConfigSettings.GetLongDelegate>("UnityEngine.RemoteConfigSettings::GetLong");
			RemoteConfigSettings.GetFloatDelegateField = IL2CPP.ResolveICall<RemoteConfigSettings.GetFloatDelegate>("UnityEngine.RemoteConfigSettings::GetFloat");
			RemoteConfigSettings.GetStringDelegateField = IL2CPP.ResolveICall<RemoteConfigSettings.GetStringDelegate>("UnityEngine.RemoteConfigSettings::GetString");
			RemoteConfigSettings.GetBoolDelegateField = IL2CPP.ResolveICall<RemoteConfigSettings.GetBoolDelegate>("UnityEngine.RemoteConfigSettings::GetBool");
			RemoteConfigSettings.HasKeyDelegateField = IL2CPP.ResolveICall<RemoteConfigSettings.HasKeyDelegate>("UnityEngine.RemoteConfigSettings::HasKey");
			RemoteConfigSettings.GetCountDelegateField = IL2CPP.ResolveICall<RemoteConfigSettings.GetCountDelegate>("UnityEngine.RemoteConfigSettings::GetCount");
			RemoteConfigSettings.GetKeysDelegateField = IL2CPP.ResolveICall<RemoteConfigSettings.GetKeysDelegate>("UnityEngine.RemoteConfigSettings::GetKeys");
			RemoteConfigSettings.GetAsScriptingObjectDelegateField = IL2CPP.ResolveICall<RemoteConfigSettings.GetAsScriptingObjectDelegate>("UnityEngine.RemoteConfigSettings::GetAsScriptingObject");
			RemoteConfigSettings.UseSafeLockDelegateField = IL2CPP.ResolveICall<RemoteConfigSettings.UseSafeLockDelegate>("UnityEngine.RemoteConfigSettings::UseSafeLock");
			RemoteConfigSettings.ReleaseSafeLockDelegateField = IL2CPP.ResolveICall<RemoteConfigSettings.ReleaseSafeLockDelegate>("UnityEngine.RemoteConfigSettings::ReleaseSafeLock");
			RemoteConfigSettings.GetSafeTopMapDelegateField = IL2CPP.ResolveICall<RemoteConfigSettings.GetSafeTopMapDelegate>("UnityEngine.RemoteConfigSettings::GetSafeTopMap");
		}

		// Token: 0x0600004A RID: 74 RVA: 0x000022B2 File Offset: 0x000004B2
		public RemoteConfigSettings(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600004B RID: 75 RVA: 0x000029B4 File Offset: 0x00000BB4
		// (set) Token: 0x0600004C RID: 76 RVA: 0x000029DC File Offset: 0x00000BDC
		public unsafe IntPtr m_Ptr
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RemoteConfigSettings.NativeFieldInfoPtr_m_Ptr);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RemoteConfigSettings.NativeFieldInfoPtr_m_Ptr)) = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00002A00 File Offset: 0x00000C00
		// (set) Token: 0x0600004E RID: 78 RVA: 0x00002A34 File Offset: 0x00000C34
		public unsafe Action<bool> Updated
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(RemoteConfigSettings.NativeFieldInfoPtr_Updated);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action<bool>>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(RemoteConfigSettings.NativeFieldInfoPtr_Updated), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0600004F RID: 79 RVA: 0x0000237C File Offset: 0x0000057C
		public void add_Updated(Action<bool> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000050 RID: 80 RVA: 0x0000237C File Offset: 0x0000057C
		public void remove_Updated(Action<bool> value)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002A59 File Offset: 0x00000C59
		public override void Finalize()
		{
			this.Destroy();
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002A70 File Offset: 0x00000C70
		public void Destroy()
		{
			bool flag = this.m_Ptr != IntPtr.Zero;
			if (flag)
			{
				RemoteConfigSettings.Internal_Destroy(this.m_Ptr);
				this.m_Ptr = IntPtr.Zero;
			}
		}

		// Token: 0x06000053 RID: 83 RVA: 0x00002AAB File Offset: 0x00000CAB
		public void Dispose()
		{
			this.Destroy();
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000054 RID: 84 RVA: 0x00002ABC File Offset: 0x00000CBC
		public static IntPtr Internal_Create(RemoteConfigSettings rcs, string configKey)
		{
			return RemoteConfigSettings.Internal_CreateDelegateField(IL2CPP.Il2CppObjectBaseToPtr(rcs), IL2CPP.ManagedStringToIl2Cpp(configKey));
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002ADA File Offset: 0x00000CDA
		public static void Internal_Destroy(IntPtr ptr)
		{
			RemoteConfigSettings.Internal_DestroyDelegateField(ptr);
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002AEA File Offset: 0x00000CEA
		public static bool QueueConfig(string name, Object param, [Optional] int ver, [Optional] string prefix)
		{
			return RemoteConfigSettings.QueueConfigDelegateField(IL2CPP.ManagedStringToIl2Cpp(name), IL2CPP.Il2CppObjectBaseToPtr(param), ver, IL2CPP.ManagedStringToIl2Cpp(prefix));
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00002B15 File Offset: 0x00000D15
		public static bool SendDeviceInfoInConfigRequest()
		{
			return RemoteConfigSettings.SendDeviceInfoInConfigRequestDelegateField();
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00002B21 File Offset: 0x00000D21
		public static void AddSessionTag(string tag)
		{
			RemoteConfigSettings.AddSessionTagDelegateField(IL2CPP.ManagedStringToIl2Cpp(tag));
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00002B36 File Offset: 0x00000D36
		public void ForceUpdate()
		{
			RemoteConfigSettings.ForceUpdateDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00002B48 File Offset: 0x00000D48
		public bool WasLastUpdatedFromServer()
		{
			return RemoteConfigSettings.WasLastUpdatedFromServerDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00002B5C File Offset: 0x00000D5C
		public int GetInt(string key)
		{
			return this.GetInt(key, 0);
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00002B76 File Offset: 0x00000D76
		public int GetInt(string key, int defaultValue)
		{
			return RemoteConfigSettings.GetIntDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(key), defaultValue);
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00002B98 File Offset: 0x00000D98
		public long GetLong(string key)
		{
			return this.GetLong(key, 0L);
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00002BB3 File Offset: 0x00000DB3
		public long GetLong(string key, long defaultValue)
		{
			return RemoteConfigSettings.GetLongDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(key), defaultValue);
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00002BD4 File Offset: 0x00000DD4
		public float GetFloat(string key)
		{
			return this.GetFloat(key, 0f);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00002BF2 File Offset: 0x00000DF2
		public float GetFloat(string key, float defaultValue)
		{
			return RemoteConfigSettings.GetFloatDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(key), defaultValue);
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00002C14 File Offset: 0x00000E14
		public string GetString(string key)
		{
			return this.GetString(key, "");
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00002C34 File Offset: 0x00000E34
		public string GetString(string key, string defaultValue)
		{
			IntPtr intPtr = RemoteConfigSettings.GetStringDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(key), IL2CPP.ManagedStringToIl2Cpp(defaultValue));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00002C70 File Offset: 0x00000E70
		public bool GetBool(string key)
		{
			return this.GetBool(key, false);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00002C8A File Offset: 0x00000E8A
		public bool GetBool(string key, bool defaultValue)
		{
			return RemoteConfigSettings.GetBoolDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(key), defaultValue);
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00002CA9 File Offset: 0x00000EA9
		public bool HasKey(string key)
		{
			return RemoteConfigSettings.HasKeyDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.ManagedStringToIl2Cpp(key));
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00002CC4 File Offset: 0x00000EC4
		public int GetCount()
		{
			return RemoteConfigSettings.GetCountDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00002CD8 File Offset: 0x00000ED8
		public Il2CppStringArray GetKeys()
		{
			IntPtr intPtr = RemoteConfigSettings.GetKeysDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00002D10 File Offset: 0x00000F10
		public Object GetObject(Type type, [Optional] string key)
		{
			bool flag = type == null;
			if (flag)
			{
				throw new ArgumentNullException("type");
			}
			bool flag2 = type.IsAbstract || type.IsSubclassOf(Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Object>()));
			if (flag2)
			{
				throw new ArgumentException("Cannot deserialize to new instances of type '" + type.Name + ".'");
			}
			return this.GetAsScriptingObject(type, null, key);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00002D78 File Offset: 0x00000F78
		public Object GetObject(string key, Object defaultValue)
		{
			bool flag = defaultValue == null;
			if (flag)
			{
				throw new ArgumentNullException("defaultValue");
			}
			Type type = defaultValue.GetType();
			bool flag2 = type.IsAbstract || type.IsSubclassOf(Type.GetTypeFromHandle(RuntimeReflectionHelper.GetRuntimeTypeHandle<Object>()));
			if (flag2)
			{
				throw new ArgumentException("Cannot deserialize to new instances of type '" + type.Name + ".'");
			}
			return this.GetAsScriptingObject(type, defaultValue, key);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00002DE8 File Offset: 0x00000FE8
		public Object GetAsScriptingObject(Type t, Object defaultValue, string key)
		{
			IntPtr intPtr = RemoteConfigSettings.GetAsScriptingObjectDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this), IL2CPP.Il2CppObjectBaseToPtr(t), IL2CPP.Il2CppObjectBaseToPtr(defaultValue), IL2CPP.ManagedStringToIl2Cpp(key));
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Object>(intPtr2) : null;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00002E38 File Offset: 0x00001038
		public IDictionary<string, Object> GetDictionary([Optional] string key)
		{
			this.UseSafeLock();
			IDictionary<string, Object> dictionary = RemoteConfigSettingsHelper.GetDictionary(this.GetSafeTopMap(), key);
			this.ReleaseSafeLock();
			return dictionary;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00002E66 File Offset: 0x00001066
		public void UseSafeLock()
		{
			RemoteConfigSettings.UseSafeLockDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00002E78 File Offset: 0x00001078
		public void ReleaseSafeLock()
		{
			RemoteConfigSettings.ReleaseSafeLockDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00002E8A File Offset: 0x0000108A
		public IntPtr GetSafeTopMap()
		{
			return RemoteConfigSettings.GetSafeTopMapDelegateField(IL2CPP.Il2CppObjectBaseToPtrNotNull(this));
		}

		// Token: 0x04000017 RID: 23
		private static readonly IntPtr NativeFieldInfoPtr_m_Ptr;

		// Token: 0x04000018 RID: 24
		private static readonly IntPtr NativeFieldInfoPtr_Updated;

		// Token: 0x04000019 RID: 25
		private static readonly IntPtr NativeMethodInfoPtr_RemoteConfigSettingsUpdated_Internal_Static_Void_RemoteConfigSettings_Boolean_0;

		// Token: 0x0400001A RID: 26
		private static readonly RemoteConfigSettings.Internal_CreateDelegate Internal_CreateDelegateField;

		// Token: 0x0400001B RID: 27
		private static readonly RemoteConfigSettings.Internal_DestroyDelegate Internal_DestroyDelegateField;

		// Token: 0x0400001C RID: 28
		private static readonly RemoteConfigSettings.QueueConfigDelegate QueueConfigDelegateField;

		// Token: 0x0400001D RID: 29
		private static readonly RemoteConfigSettings.SendDeviceInfoInConfigRequestDelegate SendDeviceInfoInConfigRequestDelegateField;

		// Token: 0x0400001E RID: 30
		private static readonly RemoteConfigSettings.AddSessionTagDelegate AddSessionTagDelegateField;

		// Token: 0x0400001F RID: 31
		private static readonly RemoteConfigSettings.ForceUpdateDelegate ForceUpdateDelegateField;

		// Token: 0x04000020 RID: 32
		private static readonly RemoteConfigSettings.WasLastUpdatedFromServerDelegate WasLastUpdatedFromServerDelegateField;

		// Token: 0x04000021 RID: 33
		private static readonly RemoteConfigSettings.GetIntDelegate GetIntDelegateField;

		// Token: 0x04000022 RID: 34
		private static readonly RemoteConfigSettings.GetLongDelegate GetLongDelegateField;

		// Token: 0x04000023 RID: 35
		private static readonly RemoteConfigSettings.GetFloatDelegate GetFloatDelegateField;

		// Token: 0x04000024 RID: 36
		private static readonly RemoteConfigSettings.GetStringDelegate GetStringDelegateField;

		// Token: 0x04000025 RID: 37
		private static readonly RemoteConfigSettings.GetBoolDelegate GetBoolDelegateField;

		// Token: 0x04000026 RID: 38
		private static readonly RemoteConfigSettings.HasKeyDelegate HasKeyDelegateField;

		// Token: 0x04000027 RID: 39
		private static readonly RemoteConfigSettings.GetCountDelegate GetCountDelegateField;

		// Token: 0x04000028 RID: 40
		private static readonly RemoteConfigSettings.GetKeysDelegate GetKeysDelegateField;

		// Token: 0x04000029 RID: 41
		private static readonly RemoteConfigSettings.GetAsScriptingObjectDelegate GetAsScriptingObjectDelegateField;

		// Token: 0x0400002A RID: 42
		private static readonly RemoteConfigSettings.UseSafeLockDelegate UseSafeLockDelegateField;

		// Token: 0x0400002B RID: 43
		private static readonly RemoteConfigSettings.ReleaseSafeLockDelegate ReleaseSafeLockDelegateField;

		// Token: 0x0400002C RID: 44
		private static readonly RemoteConfigSettings.GetSafeTopMapDelegate GetSafeTopMapDelegateField;

		// Token: 0x02000013 RID: 19
		// (Invoke) Token: 0x06000070 RID: 112
		private delegate IntPtr Internal_CreateDelegate(IntPtr rcs, IntPtr configKey);

		// Token: 0x02000014 RID: 20
		// (Invoke) Token: 0x06000072 RID: 114
		private delegate void Internal_DestroyDelegate(IntPtr ptr);

		// Token: 0x02000015 RID: 21
		// (Invoke) Token: 0x06000074 RID: 116
		private delegate bool QueueConfigDelegate(IntPtr name, IntPtr param, int ver, IntPtr prefix);

		// Token: 0x02000016 RID: 22
		// (Invoke) Token: 0x06000076 RID: 118
		private delegate bool SendDeviceInfoInConfigRequestDelegate();

		// Token: 0x02000017 RID: 23
		// (Invoke) Token: 0x06000078 RID: 120
		private delegate void AddSessionTagDelegate(IntPtr tag);

		// Token: 0x02000018 RID: 24
		// (Invoke) Token: 0x0600007A RID: 122
		private delegate void ForceUpdateDelegate(IntPtr @this);

		// Token: 0x02000019 RID: 25
		// (Invoke) Token: 0x0600007C RID: 124
		private delegate bool WasLastUpdatedFromServerDelegate(IntPtr @this);

		// Token: 0x0200001A RID: 26
		// (Invoke) Token: 0x0600007E RID: 126
		private delegate int GetIntDelegate(IntPtr @this, IntPtr key, int defaultValue);

		// Token: 0x0200001B RID: 27
		// (Invoke) Token: 0x06000080 RID: 128
		private delegate long GetLongDelegate(IntPtr @this, IntPtr key, long defaultValue);

		// Token: 0x0200001C RID: 28
		// (Invoke) Token: 0x06000082 RID: 130
		private delegate float GetFloatDelegate(IntPtr @this, IntPtr key, float defaultValue);

		// Token: 0x0200001D RID: 29
		// (Invoke) Token: 0x06000084 RID: 132
		private delegate IntPtr GetStringDelegate(IntPtr @this, IntPtr key, IntPtr defaultValue);

		// Token: 0x0200001E RID: 30
		// (Invoke) Token: 0x06000086 RID: 134
		private delegate bool GetBoolDelegate(IntPtr @this, IntPtr key, bool defaultValue);

		// Token: 0x0200001F RID: 31
		// (Invoke) Token: 0x06000088 RID: 136
		private delegate bool HasKeyDelegate(IntPtr @this, IntPtr key);

		// Token: 0x02000020 RID: 32
		// (Invoke) Token: 0x0600008A RID: 138
		private delegate int GetCountDelegate(IntPtr @this);

		// Token: 0x02000021 RID: 33
		// (Invoke) Token: 0x0600008C RID: 140
		private delegate IntPtr GetKeysDelegate(IntPtr @this);

		// Token: 0x02000022 RID: 34
		// (Invoke) Token: 0x0600008E RID: 142
		private delegate IntPtr GetAsScriptingObjectDelegate(IntPtr @this, IntPtr t, IntPtr defaultValue, IntPtr key);

		// Token: 0x02000023 RID: 35
		// (Invoke) Token: 0x06000090 RID: 144
		private delegate void UseSafeLockDelegate(IntPtr @this);

		// Token: 0x02000024 RID: 36
		// (Invoke) Token: 0x06000092 RID: 146
		private delegate void ReleaseSafeLockDelegate(IntPtr @this);

		// Token: 0x02000025 RID: 37
		// (Invoke) Token: 0x06000094 RID: 148
		private delegate IntPtr GetSafeTopMapDelegate(IntPtr @this);
	}
}
