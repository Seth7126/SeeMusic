using System;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine
{
	// Token: 0x02000026 RID: 38
	public static class RemoteConfigSettingsHelper : Object
	{
		// Token: 0x06000095 RID: 149 RVA: 0x00002E9C File Offset: 0x0000109C
		// Note: this type is marked as 'beforefieldinit'.
		static RemoteConfigSettingsHelper()
		{
			Il2CppClassPointerStore<RemoteConfigSettingsHelper>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.UnityAnalyticsModule.dll", "UnityEngine", "RemoteConfigSettingsHelper");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<RemoteConfigSettingsHelper>.NativeClassPtr);
			RemoteConfigSettingsHelper.GetSafeMapDelegateField = IL2CPP.ResolveICall<RemoteConfigSettingsHelper.GetSafeMapDelegate>("UnityEngine.RemoteConfigSettingsHelper::GetSafeMap");
			RemoteConfigSettingsHelper.GetSafeMapKeysDelegateField = IL2CPP.ResolveICall<RemoteConfigSettingsHelper.GetSafeMapKeysDelegate>("UnityEngine.RemoteConfigSettingsHelper::GetSafeMapKeys");
			RemoteConfigSettingsHelper.GetSafeMapTypesDelegateField = IL2CPP.ResolveICall<RemoteConfigSettingsHelper.GetSafeMapTypesDelegate>("UnityEngine.RemoteConfigSettingsHelper::GetSafeMapTypes");
			RemoteConfigSettingsHelper.GetSafeNumberDelegateField = IL2CPP.ResolveICall<RemoteConfigSettingsHelper.GetSafeNumberDelegate>("UnityEngine.RemoteConfigSettingsHelper::GetSafeNumber");
			RemoteConfigSettingsHelper.GetSafeFloatDelegateField = IL2CPP.ResolveICall<RemoteConfigSettingsHelper.GetSafeFloatDelegate>("UnityEngine.RemoteConfigSettingsHelper::GetSafeFloat");
			RemoteConfigSettingsHelper.GetSafeBoolDelegateField = IL2CPP.ResolveICall<RemoteConfigSettingsHelper.GetSafeBoolDelegate>("UnityEngine.RemoteConfigSettingsHelper::GetSafeBool");
			RemoteConfigSettingsHelper.GetSafeStringValueDelegateField = IL2CPP.ResolveICall<RemoteConfigSettingsHelper.GetSafeStringValueDelegate>("UnityEngine.RemoteConfigSettingsHelper::GetSafeStringValue");
			RemoteConfigSettingsHelper.GetSafeArrayDelegateField = IL2CPP.ResolveICall<RemoteConfigSettingsHelper.GetSafeArrayDelegate>("UnityEngine.RemoteConfigSettingsHelper::GetSafeArray");
			RemoteConfigSettingsHelper.GetSafeArraySizeDelegateField = IL2CPP.ResolveICall<RemoteConfigSettingsHelper.GetSafeArraySizeDelegate>("UnityEngine.RemoteConfigSettingsHelper::GetSafeArraySize");
			RemoteConfigSettingsHelper.GetSafeArrayArrayDelegateField = IL2CPP.ResolveICall<RemoteConfigSettingsHelper.GetSafeArrayArrayDelegate>("UnityEngine.RemoteConfigSettingsHelper::GetSafeArrayArray");
			RemoteConfigSettingsHelper.GetSafeArrayMapDelegateField = IL2CPP.ResolveICall<RemoteConfigSettingsHelper.GetSafeArrayMapDelegate>("UnityEngine.RemoteConfigSettingsHelper::GetSafeArrayMap");
			RemoteConfigSettingsHelper.GetSafeArrayTypeDelegateField = IL2CPP.ResolveICall<RemoteConfigSettingsHelper.GetSafeArrayTypeDelegate>("UnityEngine.RemoteConfigSettingsHelper::GetSafeArrayType");
			RemoteConfigSettingsHelper.GetSafeNumberArrayDelegateField = IL2CPP.ResolveICall<RemoteConfigSettingsHelper.GetSafeNumberArrayDelegate>("UnityEngine.RemoteConfigSettingsHelper::GetSafeNumberArray");
			RemoteConfigSettingsHelper.GetSafeArrayFloatDelegateField = IL2CPP.ResolveICall<RemoteConfigSettingsHelper.GetSafeArrayFloatDelegate>("UnityEngine.RemoteConfigSettingsHelper::GetSafeArrayFloat");
			RemoteConfigSettingsHelper.GetSafeArrayBoolDelegateField = IL2CPP.ResolveICall<RemoteConfigSettingsHelper.GetSafeArrayBoolDelegate>("UnityEngine.RemoteConfigSettingsHelper::GetSafeArrayBool");
			RemoteConfigSettingsHelper.GetSafeArrayStringValueDelegateField = IL2CPP.ResolveICall<RemoteConfigSettingsHelper.GetSafeArrayStringValueDelegate>("UnityEngine.RemoteConfigSettingsHelper::GetSafeArrayStringValue");
		}

		// Token: 0x06000096 RID: 150 RVA: 0x000022B2 File Offset: 0x000004B2
		public RemoteConfigSettingsHelper(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00002FBC File Offset: 0x000011BC
		public static IntPtr GetSafeMap(IntPtr m, string key)
		{
			return RemoteConfigSettingsHelper.GetSafeMapDelegateField(m, IL2CPP.ManagedStringToIl2Cpp(key));
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00002FD8 File Offset: 0x000011D8
		public static Il2CppStringArray GetSafeMapKeys(IntPtr m)
		{
			IntPtr intPtr = RemoteConfigSettingsHelper.GetSafeMapKeysDelegateField(m);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStringArray>(intPtr2) : null;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x0000300C File Offset: 0x0000120C
		public static Il2CppStructArray<RemoteConfigSettingsHelper.Tag> GetSafeMapTypes(IntPtr m)
		{
			IntPtr intPtr = RemoteConfigSettingsHelper.GetSafeMapTypesDelegateField(m);
			IntPtr intPtr2 = intPtr;
			return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<RemoteConfigSettingsHelper.Tag>>(intPtr2) : null;
		}

		// Token: 0x0600009A RID: 154 RVA: 0x0000303F File Offset: 0x0000123F
		public static long GetSafeNumber(IntPtr m, string key, long defaultValue)
		{
			return RemoteConfigSettingsHelper.GetSafeNumberDelegateField(m, IL2CPP.ManagedStringToIl2Cpp(key), defaultValue);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x0000305C File Offset: 0x0000125C
		public static float GetSafeFloat(IntPtr m, string key, float defaultValue)
		{
			return RemoteConfigSettingsHelper.GetSafeFloatDelegateField(m, IL2CPP.ManagedStringToIl2Cpp(key), defaultValue);
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00003079 File Offset: 0x00001279
		public static bool GetSafeBool(IntPtr m, string key, bool defaultValue)
		{
			return RemoteConfigSettingsHelper.GetSafeBoolDelegateField(m, IL2CPP.ManagedStringToIl2Cpp(key), defaultValue);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00003098 File Offset: 0x00001298
		public static string GetSafeStringValue(IntPtr m, string key, string defaultValue)
		{
			IntPtr intPtr = RemoteConfigSettingsHelper.GetSafeStringValueDelegateField(m, IL2CPP.ManagedStringToIl2Cpp(key), IL2CPP.ManagedStringToIl2Cpp(defaultValue));
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x000030D2 File Offset: 0x000012D2
		public static IntPtr GetSafeArray(IntPtr m, string key)
		{
			return RemoteConfigSettingsHelper.GetSafeArrayDelegateField(m, IL2CPP.ManagedStringToIl2Cpp(key));
		}

		// Token: 0x0600009F RID: 159 RVA: 0x000030EB File Offset: 0x000012EB
		public static long GetSafeArraySize(IntPtr a)
		{
			return RemoteConfigSettingsHelper.GetSafeArraySizeDelegateField(a);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x000030FB File Offset: 0x000012FB
		public static IntPtr GetSafeArrayArray(IntPtr a, long i)
		{
			return RemoteConfigSettingsHelper.GetSafeArrayArrayDelegateField(a, i);
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000310F File Offset: 0x0000130F
		public static IntPtr GetSafeArrayMap(IntPtr a, long i)
		{
			return RemoteConfigSettingsHelper.GetSafeArrayMapDelegateField(a, i);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00003123 File Offset: 0x00001323
		public static RemoteConfigSettingsHelper.Tag GetSafeArrayType(IntPtr a, long i)
		{
			return RemoteConfigSettingsHelper.GetSafeArrayTypeDelegateField(a, i);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00003137 File Offset: 0x00001337
		public static long GetSafeNumberArray(IntPtr a, long i)
		{
			return RemoteConfigSettingsHelper.GetSafeNumberArrayDelegateField(a, i);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x0000314B File Offset: 0x0000134B
		public static float GetSafeArrayFloat(IntPtr a, long i)
		{
			return RemoteConfigSettingsHelper.GetSafeArrayFloatDelegateField(a, i);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000315F File Offset: 0x0000135F
		public static bool GetSafeArrayBool(IntPtr a, long i)
		{
			return RemoteConfigSettingsHelper.GetSafeArrayBoolDelegateField(a, i);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00003174 File Offset: 0x00001374
		public static string GetSafeArrayStringValue(IntPtr a, long i)
		{
			IntPtr intPtr = RemoteConfigSettingsHelper.GetSafeArrayStringValueDelegateField(a, i);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x000031A0 File Offset: 0x000013A0
		public static IDictionary<string, Object> GetDictionary(IntPtr m, string key)
		{
			bool flag = m == IntPtr.Zero;
			IDictionary<string, Object> dictionary;
			if (flag)
			{
				dictionary = null;
			}
			else
			{
				bool flag2 = !string.IsNullOrEmpty(key);
				if (flag2)
				{
					m = RemoteConfigSettingsHelper.GetSafeMap(m, key);
					bool flag3 = m == IntPtr.Zero;
					if (flag3)
					{
						return null;
					}
				}
				dictionary = RemoteConfigSettingsHelper.GetDictionary(m);
			}
			return dictionary;
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x000031F8 File Offset: 0x000013F8
		public static IDictionary<string, Object> GetDictionary(IntPtr m)
		{
			bool flag = m == IntPtr.Zero;
			IDictionary<string, Object> dictionary;
			if (flag)
			{
				dictionary = null;
			}
			else
			{
				IDictionary<string, Object> dictionary2 = new Dictionary<string, Object>();
				Il2CppStructArray<RemoteConfigSettingsHelper.Tag> safeMapTypes = RemoteConfigSettingsHelper.GetSafeMapTypes(m);
				Il2CppStringArray safeMapKeys = RemoteConfigSettingsHelper.GetSafeMapKeys(m);
				for (int i = 0; i < safeMapKeys.Length; i++)
				{
					RemoteConfigSettingsHelper.SetDictKeyType(m, dictionary2, safeMapKeys[i], safeMapTypes[i]);
				}
				dictionary = dictionary2;
			}
			return dictionary;
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00003260 File Offset: 0x00001460
		public static Object GetArrayArrayEntries(IntPtr a, long i)
		{
			return RemoteConfigSettingsHelper.GetArrayEntries(RemoteConfigSettingsHelper.GetSafeArrayArray(a, i));
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00003280 File Offset: 0x00001480
		public static IDictionary<string, Object> GetArrayMapEntries(IntPtr a, long i)
		{
			return RemoteConfigSettingsHelper.GetDictionary(RemoteConfigSettingsHelper.GetSafeArrayMap(a, i));
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000237C File Offset: 0x0000057C
		public static Object GetArrayEntries(IntPtr a)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x060000AC RID: 172 RVA: 0x000032A0 File Offset: 0x000014A0
		public static Object GetMixedArrayEntries(IntPtr a)
		{
			long safeArraySize = RemoteConfigSettingsHelper.GetSafeArraySize(a);
			bool flag = safeArraySize == 0L;
			Object @object;
			if (flag)
			{
				@object = null;
			}
			else
			{
				Il2CppReferenceArray<Object> il2CppReferenceArray = new Il2CppReferenceArray<Object>((long)(checked((IntPtr)safeArraySize)));
				for (long num = 0L; num < safeArraySize; num += 1L)
				{
					checked
					{
						switch (RemoteConfigSettingsHelper.GetSafeArrayType(a, num))
						{
						case RemoteConfigSettingsHelper.Tag.kIntVal:
						case RemoteConfigSettingsHelper.Tag.kInt64Val:
							il2CppReferenceArray[(int)((IntPtr)num)] = RemoteConfigSettingsHelper.GetSafeNumberArray(a, num);
							break;
						case RemoteConfigSettingsHelper.Tag.kDoubleVal:
							il2CppReferenceArray[(int)((IntPtr)num)] = RemoteConfigSettingsHelper.GetSafeArrayFloat(a, num);
							break;
						case RemoteConfigSettingsHelper.Tag.kBoolVal:
							il2CppReferenceArray[(int)((IntPtr)num)] = RemoteConfigSettingsHelper.GetSafeArrayBool(a, num);
							break;
						case RemoteConfigSettingsHelper.Tag.kStringVal:
							il2CppReferenceArray[(int)((IntPtr)num)] = RemoteConfigSettingsHelper.GetSafeArrayStringValue(a, num);
							break;
						case RemoteConfigSettingsHelper.Tag.kArrayVal:
							il2CppReferenceArray[(int)((IntPtr)num)] = RemoteConfigSettingsHelper.GetArrayArrayEntries(a, num);
							break;
						case RemoteConfigSettingsHelper.Tag.kMapVal:
							il2CppReferenceArray[(int)((IntPtr)num)] = RemoteConfigSettingsHelper.GetArrayMapEntries(a, num);
							break;
						}
					}
				}
				@object = il2CppReferenceArray;
			}
			return @object;
		}

		// Token: 0x060000AD RID: 173 RVA: 0x0000237C File Offset: 0x0000057C
		public static void SetDictKeyType(IntPtr m, IDictionary<string, Object> dict, string key, RemoteConfigSettingsHelper.Tag tag)
		{
			throw new NotSupportedException("Method unstripping failed");
		}

		// Token: 0x0400002D RID: 45
		private static readonly RemoteConfigSettingsHelper.GetSafeMapDelegate GetSafeMapDelegateField;

		// Token: 0x0400002E RID: 46
		private static readonly RemoteConfigSettingsHelper.GetSafeMapKeysDelegate GetSafeMapKeysDelegateField;

		// Token: 0x0400002F RID: 47
		private static readonly RemoteConfigSettingsHelper.GetSafeMapTypesDelegate GetSafeMapTypesDelegateField;

		// Token: 0x04000030 RID: 48
		private static readonly RemoteConfigSettingsHelper.GetSafeNumberDelegate GetSafeNumberDelegateField;

		// Token: 0x04000031 RID: 49
		private static readonly RemoteConfigSettingsHelper.GetSafeFloatDelegate GetSafeFloatDelegateField;

		// Token: 0x04000032 RID: 50
		private static readonly RemoteConfigSettingsHelper.GetSafeBoolDelegate GetSafeBoolDelegateField;

		// Token: 0x04000033 RID: 51
		private static readonly RemoteConfigSettingsHelper.GetSafeStringValueDelegate GetSafeStringValueDelegateField;

		// Token: 0x04000034 RID: 52
		private static readonly RemoteConfigSettingsHelper.GetSafeArrayDelegate GetSafeArrayDelegateField;

		// Token: 0x04000035 RID: 53
		private static readonly RemoteConfigSettingsHelper.GetSafeArraySizeDelegate GetSafeArraySizeDelegateField;

		// Token: 0x04000036 RID: 54
		private static readonly RemoteConfigSettingsHelper.GetSafeArrayArrayDelegate GetSafeArrayArrayDelegateField;

		// Token: 0x04000037 RID: 55
		private static readonly RemoteConfigSettingsHelper.GetSafeArrayMapDelegate GetSafeArrayMapDelegateField;

		// Token: 0x04000038 RID: 56
		private static readonly RemoteConfigSettingsHelper.GetSafeArrayTypeDelegate GetSafeArrayTypeDelegateField;

		// Token: 0x04000039 RID: 57
		private static readonly RemoteConfigSettingsHelper.GetSafeNumberArrayDelegate GetSafeNumberArrayDelegateField;

		// Token: 0x0400003A RID: 58
		private static readonly RemoteConfigSettingsHelper.GetSafeArrayFloatDelegate GetSafeArrayFloatDelegateField;

		// Token: 0x0400003B RID: 59
		private static readonly RemoteConfigSettingsHelper.GetSafeArrayBoolDelegate GetSafeArrayBoolDelegateField;

		// Token: 0x0400003C RID: 60
		private static readonly RemoteConfigSettingsHelper.GetSafeArrayStringValueDelegate GetSafeArrayStringValueDelegateField;

		// Token: 0x02000027 RID: 39
		public enum Tag
		{
			// Token: 0x0400003E RID: 62
			kUnknown,
			// Token: 0x0400003F RID: 63
			kIntVal,
			// Token: 0x04000040 RID: 64
			kInt64Val,
			// Token: 0x04000041 RID: 65
			kUInt64Val,
			// Token: 0x04000042 RID: 66
			kDoubleVal,
			// Token: 0x04000043 RID: 67
			kBoolVal,
			// Token: 0x04000044 RID: 68
			kStringVal,
			// Token: 0x04000045 RID: 69
			kArrayVal,
			// Token: 0x04000046 RID: 70
			kMixedArrayVal,
			// Token: 0x04000047 RID: 71
			kMapVal,
			// Token: 0x04000048 RID: 72
			kMaxTags
		}

		// Token: 0x02000028 RID: 40
		// (Invoke) Token: 0x060000AF RID: 175
		private delegate IntPtr GetSafeMapDelegate(IntPtr m, IntPtr key);

		// Token: 0x02000029 RID: 41
		// (Invoke) Token: 0x060000B1 RID: 177
		private delegate IntPtr GetSafeMapKeysDelegate(IntPtr m);

		// Token: 0x0200002A RID: 42
		// (Invoke) Token: 0x060000B3 RID: 179
		private delegate IntPtr GetSafeMapTypesDelegate(IntPtr m);

		// Token: 0x0200002B RID: 43
		// (Invoke) Token: 0x060000B5 RID: 181
		private delegate long GetSafeNumberDelegate(IntPtr m, IntPtr key, long defaultValue);

		// Token: 0x0200002C RID: 44
		// (Invoke) Token: 0x060000B7 RID: 183
		private delegate float GetSafeFloatDelegate(IntPtr m, IntPtr key, float defaultValue);

		// Token: 0x0200002D RID: 45
		// (Invoke) Token: 0x060000B9 RID: 185
		private delegate bool GetSafeBoolDelegate(IntPtr m, IntPtr key, bool defaultValue);

		// Token: 0x0200002E RID: 46
		// (Invoke) Token: 0x060000BB RID: 187
		private delegate IntPtr GetSafeStringValueDelegate(IntPtr m, IntPtr key, IntPtr defaultValue);

		// Token: 0x0200002F RID: 47
		// (Invoke) Token: 0x060000BD RID: 189
		private delegate IntPtr GetSafeArrayDelegate(IntPtr m, IntPtr key);

		// Token: 0x02000030 RID: 48
		// (Invoke) Token: 0x060000BF RID: 191
		private delegate long GetSafeArraySizeDelegate(IntPtr a);

		// Token: 0x02000031 RID: 49
		// (Invoke) Token: 0x060000C1 RID: 193
		private delegate IntPtr GetSafeArrayArrayDelegate(IntPtr a, long i);

		// Token: 0x02000032 RID: 50
		// (Invoke) Token: 0x060000C3 RID: 195
		private delegate IntPtr GetSafeArrayMapDelegate(IntPtr a, long i);

		// Token: 0x02000033 RID: 51
		// (Invoke) Token: 0x060000C5 RID: 197
		private delegate RemoteConfigSettingsHelper.Tag GetSafeArrayTypeDelegate(IntPtr a, long i);

		// Token: 0x02000034 RID: 52
		// (Invoke) Token: 0x060000C7 RID: 199
		private delegate long GetSafeNumberArrayDelegate(IntPtr a, long i);

		// Token: 0x02000035 RID: 53
		// (Invoke) Token: 0x060000C9 RID: 201
		private delegate float GetSafeArrayFloatDelegate(IntPtr a, long i);

		// Token: 0x02000036 RID: 54
		// (Invoke) Token: 0x060000CB RID: 203
		private delegate bool GetSafeArrayBoolDelegate(IntPtr a, long i);

		// Token: 0x02000037 RID: 55
		// (Invoke) Token: 0x060000CD RID: 205
		private delegate IntPtr GetSafeArrayStringValueDelegate(IntPtr a, long i);
	}
}
