using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Reflection;
using UnityEngine;

namespace CodeStage.AntiCheat.Storage
{
	// Token: 0x02000009 RID: 9
	public static class ObscuredPrefs : global::Il2CppSystem.Object
	{
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00003C58 File Offset: 0x00001E58
		// (set) Token: 0x0600006D RID: 109 RVA: 0x00003C0C File Offset: 0x00001E0C
		public unsafe static string CryptoKey
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092550, XrefRangeEnd = 1092554, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_get_CryptoKey_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092544, XrefRangeEnd = 1092550, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_set_CryptoKey_Public_Static_set_Void_String_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00003C94 File Offset: 0x00001E94
		// (set) Token: 0x06000070 RID: 112 RVA: 0x00003CD0 File Offset: 0x00001ED0
		public unsafe static string DeviceId
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092554, XrefRangeEnd = 1092571, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_get_DeviceId_Public_Static_get_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092571, XrefRangeEnd = 1092577, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_set_DeviceId_Public_Static_set_Void_String_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00003D1C File Offset: 0x00001F1C
		public unsafe static uint DeviceIdHash
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 1092605, RefRangeEnd = 1092607, XrefRangeStart = 1092577, XrefRangeEnd = 1092605, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_get_DeviceIdHash_Internal_Static_get_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00003D60 File Offset: 0x00001F60
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1092618, RefRangeEnd = 1092619, XrefRangeStart = 1092607, XrefRangeEnd = 1092618, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_OnAlterationDetected(Action value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_add_OnAlterationDetected_Public_Static_add_Void_Action_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00003DAC File Offset: 0x00001FAC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092619, XrefRangeEnd = 1092630, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_OnAlterationDetected(Action value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_remove_OnAlterationDetected_Public_Static_rem_Void_Action_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00003DF8 File Offset: 0x00001FF8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1092641, RefRangeEnd = 1092642, XrefRangeStart = 1092630, XrefRangeEnd = 1092641, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void add_OnPossibleForeignSavesDetected(Action value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_add_OnPossibleForeignSavesDetected_Public_Static_add_Void_Action_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00003E44 File Offset: 0x00002044
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092642, XrefRangeEnd = 1092653, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void remove_OnPossibleForeignSavesDetected(Action value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_remove_OnPossibleForeignSavesDetected_Public_Static_rem_Void_Action_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00003E90 File Offset: 0x00002090
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092653, XrefRangeEnd = 1092674, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void ForceLockToDeviceInit()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_ForceLockToDeviceInit_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00003EC4 File Offset: 0x000020C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092674, XrefRangeEnd = 1092675, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRawValue(string encryptedKey, string encryptedValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(encryptedKey);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(encryptedValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_SetRawValue_Public_Static_Void_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00003F28 File Offset: 0x00002128
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092675, XrefRangeEnd = 1092690, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetRawValue(string key, out string encryptedKey, out string encryptedValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr = 0;
			ptr2 = &intPtr;
			ref IntPtr ptr3 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr2 = 0;
			ptr3 = &intPtr2;
			IntPtr intPtr4;
			IntPtr intPtr3 = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_GetRawValue_Public_Static_Boolean_String_byref_String_byref_String_0, 0, (void**)ptr, ref intPtr4);
			Il2CppException.RaiseExceptionIfNecessary(intPtr4);
			encryptedKey = IL2CPP.Il2CppStringToManaged(intPtr);
			encryptedValue = IL2CPP.Il2CppStringToManaged(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr3);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00003FD0 File Offset: 0x000021D0
		[CallerCount(65)]
		[CachedScanResults(RefRangeStart = 1092709, RefRangeEnd = 1092774, XrefRangeStart = 1092690, XrefRangeEnd = 1092709, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool HasKey(string key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_HasKey_Public_Static_Boolean_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00004028 File Offset: 0x00002228
		[CallerCount(52)]
		[CachedScanResults(RefRangeStart = 1092787, RefRangeEnd = 1092839, XrefRangeStart = 1092774, XrefRangeEnd = 1092787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DeleteKey(string key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_DeleteKey_Public_Static_Void_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00004074 File Offset: 0x00002274
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1092849, RefRangeEnd = 1092850, XrefRangeStart = 1092839, XrefRangeEnd = 1092849, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DeleteCryptoKey()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_DeleteCryptoKey_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600007C RID: 124 RVA: 0x000040A8 File Offset: 0x000022A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1092850, XrefRangeEnd = 1092858, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DeleteAll()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_DeleteAll_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600007D RID: 125 RVA: 0x000040DC File Offset: 0x000022DC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1037466, RefRangeEnd = 1037468, XrefRangeStart = 1037466, XrefRangeEnd = 1037468, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Save()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_Save_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00004110 File Offset: 0x00002310
		[CallerCount(38)]
		[CachedScanResults(RefRangeStart = 1092873, RefRangeEnd = 1092911, XrefRangeStart = 1092858, XrefRangeEnd = 1092873, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetInt(string key, int value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_SetInt_Public_Static_Void_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00004170 File Offset: 0x00002370
		[CallerCount(32)]
		[CachedScanResults(RefRangeStart = 1092932, RefRangeEnd = 1092964, XrefRangeStart = 1092911, XrefRangeEnd = 1092932, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int GetInt(string key, int defaultValue = 0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_GetInt_Public_Static_Int32_String_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000080 RID: 128 RVA: 0x000041DC File Offset: 0x000023DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1092979, RefRangeEnd = 1092980, XrefRangeStart = 1092964, XrefRangeEnd = 1092979, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetUInt(string key, uint value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_SetUInt_Public_Static_Void_String_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000081 RID: 129 RVA: 0x0000423C File Offset: 0x0000243C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1092993, RefRangeEnd = 1092994, XrefRangeStart = 1092980, XrefRangeEnd = 1092993, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint GetUInt(string key, uint defaultValue = 0U)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_GetUInt_Public_Static_UInt32_String_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000082 RID: 130 RVA: 0x000042A8 File Offset: 0x000024A8
		[CallerCount(53)]
		[CachedScanResults(RefRangeStart = 1093017, RefRangeEnd = 1093070, XrefRangeStart = 1092994, XrefRangeEnd = 1093017, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetString(string key, string value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_SetString_Public_Static_Void_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000083 RID: 131 RVA: 0x0000430C File Offset: 0x0000250C
		[CallerCount(21)]
		[CachedScanResults(RefRangeStart = 1093091, RefRangeEnd = 1093112, XrefRangeStart = 1093070, XrefRangeEnd = 1093091, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetString(string key, string defaultValue = "")
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(defaultValue);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_GetString_Public_Static_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00004378 File Offset: 0x00002578
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1093127, RefRangeEnd = 1093133, XrefRangeStart = 1093112, XrefRangeEnd = 1093127, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetFloat(string key, float value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_SetFloat_Public_Static_Void_String_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000043D8 File Offset: 0x000025D8
		[CallerCount(24)]
		[CachedScanResults(RefRangeStart = 1093154, RefRangeEnd = 1093178, XrefRangeStart = 1093133, XrefRangeEnd = 1093154, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float GetFloat(string key, float defaultValue = 0f)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_GetFloat_Public_Static_Single_String_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00004444 File Offset: 0x00002644
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1093193, RefRangeEnd = 1093194, XrefRangeStart = 1093178, XrefRangeEnd = 1093193, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetDouble(string key, double value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_SetDouble_Public_Static_Void_String_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000087 RID: 135 RVA: 0x000044A4 File Offset: 0x000026A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1093207, RefRangeEnd = 1093208, XrefRangeStart = 1093194, XrefRangeEnd = 1093207, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static double GetDouble(string key, double defaultValue = 0.0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_GetDouble_Public_Static_Double_String_Double_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00004510 File Offset: 0x00002710
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1093208, XrefRangeEnd = 1093223, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetDecimal(string key, Decimal value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_SetDecimal_Public_Static_Void_String_Decimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00004570 File Offset: 0x00002770
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1093223, XrefRangeEnd = 1093236, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal GetDecimal(string key, Decimal defaultValue = default(Decimal))
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_GetDecimal_Public_Static_Decimal_String_Decimal_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600008A RID: 138 RVA: 0x000045DC File Offset: 0x000027DC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1093251, RefRangeEnd = 1093252, XrefRangeStart = 1093236, XrefRangeEnd = 1093251, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetLong(string key, long value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_SetLong_Public_Static_Void_String_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600008B RID: 139 RVA: 0x0000463C File Offset: 0x0000283C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1093265, RefRangeEnd = 1093267, XrefRangeStart = 1093252, XrefRangeEnd = 1093265, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static long GetLong(string key, long defaultValue = 0L)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_GetLong_Public_Static_Int64_String_Int64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600008C RID: 140 RVA: 0x000046A8 File Offset: 0x000028A8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1093267, XrefRangeEnd = 1093282, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetULong(string key, ulong value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_SetULong_Public_Static_Void_String_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00004708 File Offset: 0x00002908
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1093282, XrefRangeEnd = 1093295, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ulong GetULong(string key, ulong defaultValue = 0UL)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_GetULong_Public_Static_UInt64_String_UInt64_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00004774 File Offset: 0x00002974
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1093310, RefRangeEnd = 1093322, XrefRangeStart = 1093295, XrefRangeEnd = 1093310, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetBool(string key, bool value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_SetBool_Public_Static_Void_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600008F RID: 143 RVA: 0x000047D4 File Offset: 0x000029D4
		[CallerCount(10)]
		[CachedScanResults(RefRangeStart = 1093335, RefRangeEnd = 1093345, XrefRangeStart = 1093322, XrefRangeEnd = 1093335, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool GetBool(string key, bool defaultValue = false)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_GetBool_Public_Static_Boolean_String_Boolean_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00004840 File Offset: 0x00002A40
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1093361, RefRangeEnd = 1093362, XrefRangeStart = 1093345, XrefRangeEnd = 1093361, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetByteArray(string key, Il2CppStructArray<byte> value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_SetByteArray_Public_Static_Void_String_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000091 RID: 145 RVA: 0x000048A4 File Offset: 0x00002AA4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1093379, RefRangeEnd = 1093380, XrefRangeStart = 1093362, XrefRangeEnd = 1093379, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> GetByteArray(string key, byte defaultValue = 0, int defaultLength = 0)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_GetByteArray_Public_Static_Il2CppStructArray_1_Byte_String_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00004928 File Offset: 0x00002B28
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1093380, XrefRangeEnd = 1093384, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string EncryptByteArrayValue(string key, Il2CppStructArray<byte> value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(value);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_EncryptByteArrayValue_Private_Static_String_String_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000093 RID: 147 RVA: 0x00004994 File Offset: 0x00002B94
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1093391, RefRangeEnd = 1093393, XrefRangeStart = 1093384, XrefRangeEnd = 1093391, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> DecryptByteArrayValue(string key, string encryptedInput, byte defaultValue, int defaultLength)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(encryptedInput);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultLength;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_DecryptByteArrayValue_Private_Static_Il2CppStructArray_1_Byte_String_String_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00004A30 File Offset: 0x00002C30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1093396, RefRangeEnd = 1093397, XrefRangeStart = 1093393, XrefRangeEnd = 1093396, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> ConstructByteArray(byte value, int length)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref value;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref length;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_ConstructByteArray_Private_Static_Il2CppStructArray_1_Byte_Byte_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x00004A9C File Offset: 0x00002C9C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1093423, RefRangeEnd = 1093424, XrefRangeStart = 1093397, XrefRangeEnd = 1093423, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetVector2(string key, Vector2 value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_SetVector2_Public_Static_Void_String_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00004AFC File Offset: 0x00002CFC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1093424, XrefRangeEnd = 1093443, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 GetVector2(string key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_GetVector2_Public_Static_Vector2_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06000097 RID: 151 RVA: 0x00004B54 File Offset: 0x00002D54
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1093457, RefRangeEnd = 1093458, XrefRangeStart = 1093443, XrefRangeEnd = 1093457, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 GetVector2(string key, Vector2 defaultValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_GetVector2_Public_Static_Vector2_String_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00004BC0 File Offset: 0x00002DC0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1093458, XrefRangeEnd = 1093472, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string EncryptVector2Value(string key, Vector2 value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_EncryptVector2Value_Private_Static_String_String_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00004C28 File Offset: 0x00002E28
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1093481, RefRangeEnd = 1093482, XrefRangeStart = 1093472, XrefRangeEnd = 1093481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector2 DecryptVector2Value(string key, string encryptedInput, Vector2 defaultValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(encryptedInput);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_DecryptVector2Value_Private_Static_Vector2_String_String_Vector2_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600009A RID: 154 RVA: 0x00004CAC File Offset: 0x00002EAC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1093578, RefRangeEnd = 1093580, XrefRangeStart = 1093482, XrefRangeEnd = 1093578, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetVector3(string key, Vector3 value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_SetVector3_Public_Static_Void_String_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x0600009B RID: 155 RVA: 0x00004D0C File Offset: 0x00002F0C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1093580, XrefRangeEnd = 1093603, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 GetVector3(string key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_GetVector3_Public_Static_Vector3_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00004D64 File Offset: 0x00002F64
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1093617, RefRangeEnd = 1093618, XrefRangeStart = 1093603, XrefRangeEnd = 1093617, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 GetVector3(string key, Vector3 defaultValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_GetVector3_Public_Static_Vector3_String_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600009D RID: 157 RVA: 0x00004DD0 File Offset: 0x00002FD0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1093618, XrefRangeEnd = 1093634, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string EncryptVector3Value(string key, Vector3 value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_EncryptVector3Value_Private_Static_String_String_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00004E38 File Offset: 0x00003038
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1093645, RefRangeEnd = 1093647, XrefRangeStart = 1093634, XrefRangeEnd = 1093645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Vector3 DecryptVector3Value(string key, string encryptedInput, Vector3 defaultValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(encryptedInput);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_DecryptVector3Value_Private_Static_Vector3_String_String_Vector3_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00004EBC File Offset: 0x000030BC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1093677, RefRangeEnd = 1093679, XrefRangeStart = 1093647, XrefRangeEnd = 1093677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetQuaternion(string key, Quaternion value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_SetQuaternion_Public_Static_Void_String_Quaternion_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00004F1C File Offset: 0x0000311C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1093679, XrefRangeEnd = 1093701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Quaternion GetQuaternion(string key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_GetQuaternion_Public_Static_Quaternion_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x00004F74 File Offset: 0x00003174
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1093715, RefRangeEnd = 1093716, XrefRangeStart = 1093701, XrefRangeEnd = 1093715, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Quaternion GetQuaternion(string key, Quaternion defaultValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_GetQuaternion_Public_Static_Quaternion_String_Quaternion_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x00004FE0 File Offset: 0x000031E0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1093716, XrefRangeEnd = 1093734, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string EncryptQuaternionValue(string key, Quaternion value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_EncryptQuaternionValue_Private_Static_String_String_Quaternion_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00005048 File Offset: 0x00003248
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1093746, RefRangeEnd = 1093748, XrefRangeStart = 1093734, XrefRangeEnd = 1093746, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Quaternion DecryptQuaternionValue(string key, string encryptedInput, Quaternion defaultValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(encryptedInput);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_DecryptQuaternionValue_Private_Static_Quaternion_String_String_Quaternion_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x000050CC File Offset: 0x000032CC
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1093768, RefRangeEnd = 1093769, XrefRangeStart = 1093748, XrefRangeEnd = 1093768, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetColor(string key, Color32 value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_SetColor_Public_Static_Void_String_Color32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x0000512C File Offset: 0x0000332C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1093769, XrefRangeEnd = 1093791, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Color32 GetColor(string key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_GetColor_Public_Static_Color32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00005184 File Offset: 0x00003384
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1093810, RefRangeEnd = 1093811, XrefRangeStart = 1093791, XrefRangeEnd = 1093810, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Color32 GetColor(string key, Color32 defaultValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_GetColor_Public_Static_Color32_String_Color32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x000051F0 File Offset: 0x000033F0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1093811, XrefRangeEnd = 1093819, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string EncryptColorValue(string key, uint value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_EncryptColorValue_Private_Static_String_String_UInt32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00005258 File Offset: 0x00003458
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1093853, RefRangeEnd = 1093855, XrefRangeStart = 1093819, XrefRangeEnd = 1093853, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetRect(string key, Rect value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_SetRect_Public_Static_Void_String_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x000052B8 File Offset: 0x000034B8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1093855, XrefRangeEnd = 1093876, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rect GetRect(string key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_GetRect_Public_Static_Rect_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00005310 File Offset: 0x00003510
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1093890, RefRangeEnd = 1093891, XrefRangeStart = 1093876, XrefRangeEnd = 1093890, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rect GetRect(string key, Rect defaultValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_GetRect_Public_Static_Rect_String_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000AB RID: 171 RVA: 0x0000537C File Offset: 0x0000357C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1093891, XrefRangeEnd = 1093913, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string EncryptRectValue(string key, Rect value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref value;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_EncryptRectValue_Private_Static_String_String_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000AC RID: 172 RVA: 0x000053E4 File Offset: 0x000035E4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1093929, RefRangeEnd = 1093931, XrefRangeStart = 1093913, XrefRangeEnd = 1093929, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Rect DecryptRectValue(string key, string encryptedInput, Rect defaultValue)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(encryptedInput);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref defaultValue;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_DecryptRectValue_Private_Static_Rect_String_String_Rect_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00005468 File Offset: 0x00003668
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1093931, XrefRangeEnd = 1093935, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MigrateFromACTkV1(string key, string cryptoKey = "e806f6")
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(cryptoKey);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_MigrateFromACTkV1_Public_Static_Boolean_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000AE RID: 174 RVA: 0x000054D8 File Offset: 0x000036D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1093935, XrefRangeEnd = 1093937, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string EncryptKeyWithACTkV1Algorithm(string key, string cryptoKey = "e806f6")
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(cryptoKey);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_EncryptKeyWithACTkV1Algorithm_Public_Static_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00005544 File Offset: 0x00003744
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1093937, XrefRangeEnd = 1093946, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SavesTampered()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_SavesTampered_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00005578 File Offset: 0x00003778
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1093946, XrefRangeEnd = 1093955, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void PossibleForeignSavesDetected()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_PossibleForeignSavesDetected_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x000055AC File Offset: 0x000037AC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1093955, XrefRangeEnd = 1093959, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetDeviceId()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_GetDeviceId_Private_Static_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x000055E8 File Offset: 0x000037E8
		[CallerCount(51)]
		[CachedScanResults(RefRangeStart = 1094007, RefRangeEnd = 1094058, XrefRangeStart = 1093959, XrefRangeEnd = 1094007, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<char> GetCryptoKey(string dynamicSuffix = null)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(dynamicSuffix);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_GetCryptoKey_Internal_Static_Il2CppStructArray_1_Char_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr3) : null;
			}
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00005648 File Offset: 0x00003848
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1094058, XrefRangeEnd = 1094066, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string EncryptKey(string key)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_EncryptKey_Internal_Static_String_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x0000569C File Offset: 0x0000389C
		[CallerCount(16)]
		[CachedScanResults(RefRangeStart = 1094097, RefRangeEnd = 1094113, XrefRangeStart = 1094066, XrefRangeEnd = 1094097, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string EncryptData(string key, Il2CppStructArray<byte> cleanBytes, ObscuredPrefs.DataType type)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(cleanBytes);
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref type;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_EncryptData_Internal_Static_String_String_Il2CppStructArray_1_Byte_DataType_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x0000571C File Offset: 0x0000391C
		[CallerCount(6)]
		[CachedScanResults(RefRangeStart = 1094173, RefRangeEnd = 1094179, XrefRangeStart = 1094113, XrefRangeEnd = 1094173, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> DecryptData(string key, string encryptedInput)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(encryptedInput);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_DecryptData_Internal_Static_Il2CppStructArray_1_Byte_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00005794 File Offset: 0x00003994
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1094183, RefRangeEnd = 1094184, XrefRangeStart = 1094179, XrefRangeEnd = 1094183, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredPrefs.DataType GetRawValueType(string value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(value);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_GetRawValueType_Internal_Static_DataType_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x000057EC File Offset: 0x000039EC
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1094309, RefRangeEnd = 1094311, XrefRangeStart = 1094184, XrefRangeEnd = 1094309, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string EncryptValue<T>(string key, T value)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = value;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref value;
			}
			ptr2 = intPtr;
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.MethodInfoStoreGeneric_EncryptValue_Internal_Static_String_String_T_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return IL2CPP.Il2CppStringToManaged(intPtr2);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00005898 File Offset: 0x00003A98
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1094448, RefRangeEnd = 1094450, XrefRangeStart = 1094311, XrefRangeEnd = 1094448, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static T DecryptValue<T>(string key, string encryptedKey, T defaultValue, string encryptedInput = null)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(encryptedKey);
			ref IntPtr ptr2 = ref ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)];
			IntPtr intPtr;
			if (!typeof(T).IsValueType)
			{
				T t = defaultValue;
				intPtr = ((t is string) ? IL2CPP.ManagedStringToIl2Cpp(t as string) : IL2CPP.Il2CppObjectBaseToPtr(t as Il2CppObjectBase));
			}
			else
			{
				intPtr = ref defaultValue;
			}
			ptr2 = intPtr;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(encryptedInput);
			IntPtr intPtr3;
			IntPtr intPtr2 = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.MethodInfoStoreGeneric_DecryptValue_Internal_Static_T_String_String_T_String_0<T>.Pointer, 0, (void**)ptr, ref intPtr3);
			Il2CppException.RaiseExceptionIfNecessary(intPtr3);
			return IL2CPP.PointerToValueGeneric<T>(intPtr2, false, true);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00005974 File Offset: 0x00003B74
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1094450, XrefRangeEnd = 1094453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> EncryptDecryptBytes(Il2CppStructArray<byte> bytes, int dataLength, Il2CppStructArray<char> key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dataLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.Il2CppObjectBaseToPtr(key);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_EncryptDecryptBytes_Private_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_Il2CppStructArray_1_Char_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00005A00 File Offset: 0x00003C00
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1094476, RefRangeEnd = 1094477, XrefRangeStart = 1094453, XrefRangeEnd = 1094476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> DecimalToBytes(Decimal dec)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref dec;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_DecimalToBytes_Private_Static_Il2CppStructArray_1_Byte_Decimal_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
			}
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00005A5C File Offset: 0x00003C5C
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1094485, RefRangeEnd = 1094486, XrefRangeStart = 1094477, XrefRangeEnd = 1094485, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Decimal BytesToDecimal(Il2CppStructArray<byte> bytes)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_BytesToDecimal_Private_Static_Decimal_Il2CppStructArray_1_Byte_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00005AB4 File Offset: 0x00003CB4
		[CallerCount(12)]
		[CachedScanResults(RefRangeStart = 1094508, RefRangeEnd = 1094520, XrefRangeStart = 1094486, XrefRangeEnd = 1094508, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static string GetEncryptedPrefsString(string key, string encryptedKey)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(encryptedKey);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_GetEncryptedPrefsString_Private_Static_String_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00005B20 File Offset: 0x00003D20
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1094539, RefRangeEnd = 1094541, XrefRangeStart = 1094520, XrefRangeEnd = 1094539, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static uint CalculateChecksum(string input)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(input);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_CalculateChecksum_Private_Static_UInt32_String_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00005B78 File Offset: 0x00003D78
		[CallerCount(0)]
		public unsafe static Color32 DecodeColor(uint encodedColor)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref encodedColor;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_DecodeColor_Private_Static_Color32_UInt32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00005BCC File Offset: 0x00003DCC
		[CallerCount(5)]
		[CachedScanResults(RefRangeStart = 1094828, RefRangeEnd = 1094833, XrefRangeStart = 1094541, XrefRangeEnd = 1094828, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static bool MigrateFromACTkV1Internal(string key, string cryptoKey)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.ManagedStringToIl2Cpp(key);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(cryptoKey);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_MigrateFromACTkV1Internal_Private_Static_Boolean_String_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00005C3C File Offset: 0x00003E3C
		[CallerCount(15)]
		[CachedScanResults(RefRangeStart = 1094838, RefRangeEnd = 1094853, XrefRangeStart = 1094833, XrefRangeEnd = 1094838, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetMigrationMode(bool enabled)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref enabled;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_SetMigrationMode_Private_Static_Void_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00005C84 File Offset: 0x00003E84
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1094853, XrefRangeEnd = 1094857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Il2CppStructArray<byte> EncryptDecryptBytesObsolete(Il2CppStructArray<byte> bytes, int dataLength, string key)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(bytes);
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref dataLength;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.ManagedStringToIl2Cpp(key);
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefs.NativeMethodInfoPtr_EncryptDecryptBytesObsolete_Private_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_String_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<byte>>(intPtr3) : null;
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00005D10 File Offset: 0x00003F10
		// Note: this type is marked as 'beforefieldinit'.
		static ObscuredPrefs()
		{
			Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.Storage", "ObscuredPrefs");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr);
			ObscuredPrefs.NativeFieldInfoPtr_PrefsKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, "PrefsKey");
			ObscuredPrefs.NativeFieldInfoPtr_RawNotFound = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, "RawNotFound");
			ObscuredPrefs.NativeFieldInfoPtr_FinalLogPrefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, "FinalLogPrefix");
			ObscuredPrefs.NativeFieldInfoPtr_Version = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, "Version");
			ObscuredPrefs.NativeFieldInfoPtr_alterationReported = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, "alterationReported");
			ObscuredPrefs.NativeFieldInfoPtr_foreignSavesReported = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, "foreignSavesReported");
			ObscuredPrefs.NativeFieldInfoPtr_deviceId = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, "deviceId");
			ObscuredPrefs.NativeFieldInfoPtr_cryptoKeyObsolete = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, "cryptoKeyObsolete");
			ObscuredPrefs.NativeFieldInfoPtr_cryptoKeyObsoleteForMigration = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, "cryptoKeyObsoleteForMigration");
			ObscuredPrefs.NativeFieldInfoPtr_deviceIdHash = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, "deviceIdHash");
			ObscuredPrefs.NativeFieldInfoPtr_OnAlterationDetected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, "OnAlterationDetected");
			ObscuredPrefs.NativeFieldInfoPtr_OnPossibleForeignSavesDetected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, "OnPossibleForeignSavesDetected");
			ObscuredPrefs.NativeFieldInfoPtr_preservePlayerPrefs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, "preservePlayerPrefs");
			ObscuredPrefs.NativeFieldInfoPtr_lockToDevice = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, "lockToDevice");
			ObscuredPrefs.NativeFieldInfoPtr_readForeignSaves = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, "readForeignSaves");
			ObscuredPrefs.NativeFieldInfoPtr_emergencyMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, "emergencyMode");
			ObscuredPrefs.NativeFieldInfoPtr_IntType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, "IntType");
			ObscuredPrefs.NativeFieldInfoPtr_UIntType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, "UIntType");
			ObscuredPrefs.NativeFieldInfoPtr_StringType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, "StringType");
			ObscuredPrefs.NativeFieldInfoPtr_FloatType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, "FloatType");
			ObscuredPrefs.NativeFieldInfoPtr_DoubleType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, "DoubleType");
			ObscuredPrefs.NativeFieldInfoPtr_DecimalType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, "DecimalType");
			ObscuredPrefs.NativeFieldInfoPtr_LongType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, "LongType");
			ObscuredPrefs.NativeFieldInfoPtr_ULongType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, "ULongType");
			ObscuredPrefs.NativeFieldInfoPtr_BoolType = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, "BoolType");
			ObscuredPrefs.NativeFieldInfoPtr_generatedCryptoKey = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, "generatedCryptoKey");
			ObscuredPrefs.NativeFieldInfoPtr_migratingFromACTkV1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, "migratingFromACTkV1");
			ObscuredPrefs.NativeMethodInfoPtr_set_CryptoKey_Public_Static_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663351);
			ObscuredPrefs.NativeMethodInfoPtr_get_CryptoKey_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663352);
			ObscuredPrefs.NativeMethodInfoPtr_get_DeviceId_Public_Static_get_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663353);
			ObscuredPrefs.NativeMethodInfoPtr_set_DeviceId_Public_Static_set_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663354);
			ObscuredPrefs.NativeMethodInfoPtr_get_DeviceIdHash_Internal_Static_get_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663355);
			ObscuredPrefs.NativeMethodInfoPtr_add_OnAlterationDetected_Public_Static_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663356);
			ObscuredPrefs.NativeMethodInfoPtr_remove_OnAlterationDetected_Public_Static_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663357);
			ObscuredPrefs.NativeMethodInfoPtr_add_OnPossibleForeignSavesDetected_Public_Static_add_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663358);
			ObscuredPrefs.NativeMethodInfoPtr_remove_OnPossibleForeignSavesDetected_Public_Static_rem_Void_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663359);
			ObscuredPrefs.NativeMethodInfoPtr_ForceLockToDeviceInit_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663360);
			ObscuredPrefs.NativeMethodInfoPtr_SetRawValue_Public_Static_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663361);
			ObscuredPrefs.NativeMethodInfoPtr_GetRawValue_Public_Static_Boolean_String_byref_String_byref_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663362);
			ObscuredPrefs.NativeMethodInfoPtr_HasKey_Public_Static_Boolean_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663363);
			ObscuredPrefs.NativeMethodInfoPtr_DeleteKey_Public_Static_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663364);
			ObscuredPrefs.NativeMethodInfoPtr_DeleteCryptoKey_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663365);
			ObscuredPrefs.NativeMethodInfoPtr_DeleteAll_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663366);
			ObscuredPrefs.NativeMethodInfoPtr_Save_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663367);
			ObscuredPrefs.NativeMethodInfoPtr_SetInt_Public_Static_Void_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663368);
			ObscuredPrefs.NativeMethodInfoPtr_GetInt_Public_Static_Int32_String_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663369);
			ObscuredPrefs.NativeMethodInfoPtr_SetUInt_Public_Static_Void_String_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663370);
			ObscuredPrefs.NativeMethodInfoPtr_GetUInt_Public_Static_UInt32_String_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663371);
			ObscuredPrefs.NativeMethodInfoPtr_SetString_Public_Static_Void_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663372);
			ObscuredPrefs.NativeMethodInfoPtr_GetString_Public_Static_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663373);
			ObscuredPrefs.NativeMethodInfoPtr_SetFloat_Public_Static_Void_String_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663374);
			ObscuredPrefs.NativeMethodInfoPtr_GetFloat_Public_Static_Single_String_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663375);
			ObscuredPrefs.NativeMethodInfoPtr_SetDouble_Public_Static_Void_String_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663376);
			ObscuredPrefs.NativeMethodInfoPtr_GetDouble_Public_Static_Double_String_Double_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663377);
			ObscuredPrefs.NativeMethodInfoPtr_SetDecimal_Public_Static_Void_String_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663378);
			ObscuredPrefs.NativeMethodInfoPtr_GetDecimal_Public_Static_Decimal_String_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663379);
			ObscuredPrefs.NativeMethodInfoPtr_SetLong_Public_Static_Void_String_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663380);
			ObscuredPrefs.NativeMethodInfoPtr_GetLong_Public_Static_Int64_String_Int64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663381);
			ObscuredPrefs.NativeMethodInfoPtr_SetULong_Public_Static_Void_String_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663382);
			ObscuredPrefs.NativeMethodInfoPtr_GetULong_Public_Static_UInt64_String_UInt64_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663383);
			ObscuredPrefs.NativeMethodInfoPtr_SetBool_Public_Static_Void_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663384);
			ObscuredPrefs.NativeMethodInfoPtr_GetBool_Public_Static_Boolean_String_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663385);
			ObscuredPrefs.NativeMethodInfoPtr_SetByteArray_Public_Static_Void_String_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663386);
			ObscuredPrefs.NativeMethodInfoPtr_GetByteArray_Public_Static_Il2CppStructArray_1_Byte_String_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663387);
			ObscuredPrefs.NativeMethodInfoPtr_EncryptByteArrayValue_Private_Static_String_String_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663388);
			ObscuredPrefs.NativeMethodInfoPtr_DecryptByteArrayValue_Private_Static_Il2CppStructArray_1_Byte_String_String_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663389);
			ObscuredPrefs.NativeMethodInfoPtr_ConstructByteArray_Private_Static_Il2CppStructArray_1_Byte_Byte_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663390);
			ObscuredPrefs.NativeMethodInfoPtr_SetVector2_Public_Static_Void_String_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663391);
			ObscuredPrefs.NativeMethodInfoPtr_GetVector2_Public_Static_Vector2_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663392);
			ObscuredPrefs.NativeMethodInfoPtr_GetVector2_Public_Static_Vector2_String_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663393);
			ObscuredPrefs.NativeMethodInfoPtr_EncryptVector2Value_Private_Static_String_String_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663394);
			ObscuredPrefs.NativeMethodInfoPtr_DecryptVector2Value_Private_Static_Vector2_String_String_Vector2_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663395);
			ObscuredPrefs.NativeMethodInfoPtr_SetVector3_Public_Static_Void_String_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663396);
			ObscuredPrefs.NativeMethodInfoPtr_GetVector3_Public_Static_Vector3_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663397);
			ObscuredPrefs.NativeMethodInfoPtr_GetVector3_Public_Static_Vector3_String_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663398);
			ObscuredPrefs.NativeMethodInfoPtr_EncryptVector3Value_Private_Static_String_String_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663399);
			ObscuredPrefs.NativeMethodInfoPtr_DecryptVector3Value_Private_Static_Vector3_String_String_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663400);
			ObscuredPrefs.NativeMethodInfoPtr_SetQuaternion_Public_Static_Void_String_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663401);
			ObscuredPrefs.NativeMethodInfoPtr_GetQuaternion_Public_Static_Quaternion_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663402);
			ObscuredPrefs.NativeMethodInfoPtr_GetQuaternion_Public_Static_Quaternion_String_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663403);
			ObscuredPrefs.NativeMethodInfoPtr_EncryptQuaternionValue_Private_Static_String_String_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663404);
			ObscuredPrefs.NativeMethodInfoPtr_DecryptQuaternionValue_Private_Static_Quaternion_String_String_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663405);
			ObscuredPrefs.NativeMethodInfoPtr_SetColor_Public_Static_Void_String_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663406);
			ObscuredPrefs.NativeMethodInfoPtr_GetColor_Public_Static_Color32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663407);
			ObscuredPrefs.NativeMethodInfoPtr_GetColor_Public_Static_Color32_String_Color32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663408);
			ObscuredPrefs.NativeMethodInfoPtr_EncryptColorValue_Private_Static_String_String_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663409);
			ObscuredPrefs.NativeMethodInfoPtr_SetRect_Public_Static_Void_String_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663410);
			ObscuredPrefs.NativeMethodInfoPtr_GetRect_Public_Static_Rect_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663411);
			ObscuredPrefs.NativeMethodInfoPtr_GetRect_Public_Static_Rect_String_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663412);
			ObscuredPrefs.NativeMethodInfoPtr_EncryptRectValue_Private_Static_String_String_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663413);
			ObscuredPrefs.NativeMethodInfoPtr_DecryptRectValue_Private_Static_Rect_String_String_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663414);
			ObscuredPrefs.NativeMethodInfoPtr_MigrateFromACTkV1_Public_Static_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663415);
			ObscuredPrefs.NativeMethodInfoPtr_EncryptKeyWithACTkV1Algorithm_Public_Static_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663416);
			ObscuredPrefs.NativeMethodInfoPtr_SavesTampered_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663417);
			ObscuredPrefs.NativeMethodInfoPtr_PossibleForeignSavesDetected_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663418);
			ObscuredPrefs.NativeMethodInfoPtr_GetDeviceId_Private_Static_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663419);
			ObscuredPrefs.NativeMethodInfoPtr_GetCryptoKey_Internal_Static_Il2CppStructArray_1_Char_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663420);
			ObscuredPrefs.NativeMethodInfoPtr_EncryptKey_Internal_Static_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663421);
			ObscuredPrefs.NativeMethodInfoPtr_EncryptData_Internal_Static_String_String_Il2CppStructArray_1_Byte_DataType_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663422);
			ObscuredPrefs.NativeMethodInfoPtr_DecryptData_Internal_Static_Il2CppStructArray_1_Byte_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663423);
			ObscuredPrefs.NativeMethodInfoPtr_GetRawValueType_Internal_Static_DataType_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663424);
			ObscuredPrefs.NativeMethodInfoPtr_EncryptValue_Internal_Static_String_String_T_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663425);
			ObscuredPrefs.NativeMethodInfoPtr_DecryptValue_Internal_Static_T_String_String_T_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663426);
			ObscuredPrefs.NativeMethodInfoPtr_EncryptDecryptBytes_Private_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_Il2CppStructArray_1_Char_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663427);
			ObscuredPrefs.NativeMethodInfoPtr_DecimalToBytes_Private_Static_Il2CppStructArray_1_Byte_Decimal_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663428);
			ObscuredPrefs.NativeMethodInfoPtr_BytesToDecimal_Private_Static_Decimal_Il2CppStructArray_1_Byte_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663429);
			ObscuredPrefs.NativeMethodInfoPtr_GetEncryptedPrefsString_Private_Static_String_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663430);
			ObscuredPrefs.NativeMethodInfoPtr_CalculateChecksum_Private_Static_UInt32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663431);
			ObscuredPrefs.NativeMethodInfoPtr_DecodeColor_Private_Static_Color32_UInt32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663432);
			ObscuredPrefs.NativeMethodInfoPtr_MigrateFromACTkV1Internal_Private_Static_Boolean_String_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663433);
			ObscuredPrefs.NativeMethodInfoPtr_SetMigrationMode_Private_Static_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663434);
			ObscuredPrefs.NativeMethodInfoPtr_EncryptDecryptBytesObsolete_Private_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr, 100663435);
		}

		// Token: 0x060000C3 RID: 195 RVA: 0x0000222C File Offset: 0x0000042C
		public ObscuredPrefs(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00006600 File Offset: 0x00004800
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x00006620 File Offset: 0x00004820
		public unsafe static string PrefsKey
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefs.NativeFieldInfoPtr_PrefsKey, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefs.NativeFieldInfoPtr_PrefsKey, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00006638 File Offset: 0x00004838
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x00006658 File Offset: 0x00004858
		public unsafe static string RawNotFound
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefs.NativeFieldInfoPtr_RawNotFound, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefs.NativeFieldInfoPtr_RawNotFound, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00006670 File Offset: 0x00004870
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x00006690 File Offset: 0x00004890
		public unsafe static string FinalLogPrefix
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefs.NativeFieldInfoPtr_FinalLogPrefix, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefs.NativeFieldInfoPtr_FinalLogPrefix, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000CA RID: 202 RVA: 0x000066A8 File Offset: 0x000048A8
		// (set) Token: 0x060000CB RID: 203 RVA: 0x000066C6 File Offset: 0x000048C6
		public unsafe static byte Version
		{
			get
			{
				byte b;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefs.NativeFieldInfoPtr_Version, (void*)(&b));
				return b;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefs.NativeFieldInfoPtr_Version, (void*)(&value));
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x060000CC RID: 204 RVA: 0x000066D8 File Offset: 0x000048D8
		// (set) Token: 0x060000CD RID: 205 RVA: 0x000066F6 File Offset: 0x000048F6
		public unsafe static bool alterationReported
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefs.NativeFieldInfoPtr_alterationReported, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefs.NativeFieldInfoPtr_alterationReported, (void*)(&value));
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x060000CE RID: 206 RVA: 0x00006708 File Offset: 0x00004908
		// (set) Token: 0x060000CF RID: 207 RVA: 0x00006726 File Offset: 0x00004926
		public unsafe static bool foreignSavesReported
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefs.NativeFieldInfoPtr_foreignSavesReported, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefs.NativeFieldInfoPtr_foreignSavesReported, (void*)(&value));
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00006738 File Offset: 0x00004938
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x00006758 File Offset: 0x00004958
		public unsafe static string deviceId
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefs.NativeFieldInfoPtr_deviceId, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefs.NativeFieldInfoPtr_deviceId, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00006770 File Offset: 0x00004970
		// (set) Token: 0x060000D3 RID: 211 RVA: 0x00006790 File Offset: 0x00004990
		public unsafe static string cryptoKeyObsolete
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefs.NativeFieldInfoPtr_cryptoKeyObsolete, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefs.NativeFieldInfoPtr_cryptoKeyObsolete, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x000067A8 File Offset: 0x000049A8
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x000067C8 File Offset: 0x000049C8
		public unsafe static string cryptoKeyObsoleteForMigration
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefs.NativeFieldInfoPtr_cryptoKeyObsoleteForMigration, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefs.NativeFieldInfoPtr_cryptoKeyObsoleteForMigration, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x000067E0 File Offset: 0x000049E0
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x000067FE File Offset: 0x000049FE
		public unsafe static uint deviceIdHash
		{
			get
			{
				uint num;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefs.NativeFieldInfoPtr_deviceIdHash, (void*)(&num));
				return num;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefs.NativeFieldInfoPtr_deviceIdHash, (void*)(&value));
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00006810 File Offset: 0x00004A10
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x0000683B File Offset: 0x00004A3B
		public unsafe static Action OnAlterationDetected
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefs.NativeFieldInfoPtr_OnAlterationDetected, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefs.NativeFieldInfoPtr_OnAlterationDetected, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00006850 File Offset: 0x00004A50
		// (set) Token: 0x060000DB RID: 219 RVA: 0x0000687B File Offset: 0x00004A7B
		public unsafe static Action OnPossibleForeignSavesDetected
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefs.NativeFieldInfoPtr_OnPossibleForeignSavesDetected, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Action>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefs.NativeFieldInfoPtr_OnPossibleForeignSavesDetected, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000DC RID: 220 RVA: 0x00006890 File Offset: 0x00004A90
		// (set) Token: 0x060000DD RID: 221 RVA: 0x000068AE File Offset: 0x00004AAE
		public unsafe static bool preservePlayerPrefs
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefs.NativeFieldInfoPtr_preservePlayerPrefs, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefs.NativeFieldInfoPtr_preservePlayerPrefs, (void*)(&value));
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000DE RID: 222 RVA: 0x000068C0 File Offset: 0x00004AC0
		// (set) Token: 0x060000DF RID: 223 RVA: 0x000068DE File Offset: 0x00004ADE
		public unsafe static ObscuredPrefs.DeviceLockLevel lockToDevice
		{
			get
			{
				ObscuredPrefs.DeviceLockLevel deviceLockLevel;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefs.NativeFieldInfoPtr_lockToDevice, (void*)(&deviceLockLevel));
				return deviceLockLevel;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefs.NativeFieldInfoPtr_lockToDevice, (void*)(&value));
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x000068F0 File Offset: 0x00004AF0
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x0000690E File Offset: 0x00004B0E
		public unsafe static bool readForeignSaves
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefs.NativeFieldInfoPtr_readForeignSaves, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefs.NativeFieldInfoPtr_readForeignSaves, (void*)(&value));
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x00006920 File Offset: 0x00004B20
		// (set) Token: 0x060000E3 RID: 227 RVA: 0x0000693E File Offset: 0x00004B3E
		public unsafe static bool emergencyMode
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefs.NativeFieldInfoPtr_emergencyMode, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefs.NativeFieldInfoPtr_emergencyMode, (void*)(&value));
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x00006950 File Offset: 0x00004B50
		// (set) Token: 0x060000E5 RID: 229 RVA: 0x0000697B File Offset: 0x00004B7B
		public unsafe static Type IntType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefs.NativeFieldInfoPtr_IntType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefs.NativeFieldInfoPtr_IntType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x00006990 File Offset: 0x00004B90
		// (set) Token: 0x060000E7 RID: 231 RVA: 0x000069BB File Offset: 0x00004BBB
		public unsafe static Type UIntType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefs.NativeFieldInfoPtr_UIntType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefs.NativeFieldInfoPtr_UIntType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x000069D0 File Offset: 0x00004BD0
		// (set) Token: 0x060000E9 RID: 233 RVA: 0x000069FB File Offset: 0x00004BFB
		public unsafe static Type StringType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefs.NativeFieldInfoPtr_StringType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefs.NativeFieldInfoPtr_StringType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000EA RID: 234 RVA: 0x00006A10 File Offset: 0x00004C10
		// (set) Token: 0x060000EB RID: 235 RVA: 0x00006A3B File Offset: 0x00004C3B
		public unsafe static Type FloatType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefs.NativeFieldInfoPtr_FloatType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefs.NativeFieldInfoPtr_FloatType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000EC RID: 236 RVA: 0x00006A50 File Offset: 0x00004C50
		// (set) Token: 0x060000ED RID: 237 RVA: 0x00006A7B File Offset: 0x00004C7B
		public unsafe static Type DoubleType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefs.NativeFieldInfoPtr_DoubleType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefs.NativeFieldInfoPtr_DoubleType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00006A90 File Offset: 0x00004C90
		// (set) Token: 0x060000EF RID: 239 RVA: 0x00006ABB File Offset: 0x00004CBB
		public unsafe static Type DecimalType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefs.NativeFieldInfoPtr_DecimalType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefs.NativeFieldInfoPtr_DecimalType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x00006AD0 File Offset: 0x00004CD0
		// (set) Token: 0x060000F1 RID: 241 RVA: 0x00006AFB File Offset: 0x00004CFB
		public unsafe static Type LongType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefs.NativeFieldInfoPtr_LongType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefs.NativeFieldInfoPtr_LongType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x00006B10 File Offset: 0x00004D10
		// (set) Token: 0x060000F3 RID: 243 RVA: 0x00006B3B File Offset: 0x00004D3B
		public unsafe static Type ULongType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefs.NativeFieldInfoPtr_ULongType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefs.NativeFieldInfoPtr_ULongType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x00006B50 File Offset: 0x00004D50
		// (set) Token: 0x060000F5 RID: 245 RVA: 0x00006B7B File Offset: 0x00004D7B
		public unsafe static Type BoolType
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefs.NativeFieldInfoPtr_BoolType, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Type>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefs.NativeFieldInfoPtr_BoolType, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x00006B90 File Offset: 0x00004D90
		// (set) Token: 0x060000F7 RID: 247 RVA: 0x00006BBB File Offset: 0x00004DBB
		public unsafe static Il2CppStructArray<char> generatedCryptoKey
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefs.NativeFieldInfoPtr_generatedCryptoKey, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppStructArray<char>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefs.NativeFieldInfoPtr_generatedCryptoKey, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x00006BD0 File Offset: 0x00004DD0
		// (set) Token: 0x060000F9 RID: 249 RVA: 0x00006BEE File Offset: 0x00004DEE
		public unsafe static bool migratingFromACTkV1
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefs.NativeFieldInfoPtr_migratingFromACTkV1, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefs.NativeFieldInfoPtr_migratingFromACTkV1, (void*)(&value));
			}
		}

		// Token: 0x0400004A RID: 74
		private static readonly IntPtr NativeFieldInfoPtr_PrefsKey;

		// Token: 0x0400004B RID: 75
		private static readonly IntPtr NativeFieldInfoPtr_RawNotFound;

		// Token: 0x0400004C RID: 76
		private static readonly IntPtr NativeFieldInfoPtr_FinalLogPrefix;

		// Token: 0x0400004D RID: 77
		private static readonly IntPtr NativeFieldInfoPtr_Version;

		// Token: 0x0400004E RID: 78
		private static readonly IntPtr NativeFieldInfoPtr_alterationReported;

		// Token: 0x0400004F RID: 79
		private static readonly IntPtr NativeFieldInfoPtr_foreignSavesReported;

		// Token: 0x04000050 RID: 80
		private static readonly IntPtr NativeFieldInfoPtr_deviceId;

		// Token: 0x04000051 RID: 81
		private static readonly IntPtr NativeFieldInfoPtr_cryptoKeyObsolete;

		// Token: 0x04000052 RID: 82
		private static readonly IntPtr NativeFieldInfoPtr_cryptoKeyObsoleteForMigration;

		// Token: 0x04000053 RID: 83
		private static readonly IntPtr NativeFieldInfoPtr_deviceIdHash;

		// Token: 0x04000054 RID: 84
		private static readonly IntPtr NativeFieldInfoPtr_OnAlterationDetected;

		// Token: 0x04000055 RID: 85
		private static readonly IntPtr NativeFieldInfoPtr_OnPossibleForeignSavesDetected;

		// Token: 0x04000056 RID: 86
		private static readonly IntPtr NativeFieldInfoPtr_preservePlayerPrefs;

		// Token: 0x04000057 RID: 87
		private static readonly IntPtr NativeFieldInfoPtr_lockToDevice;

		// Token: 0x04000058 RID: 88
		private static readonly IntPtr NativeFieldInfoPtr_readForeignSaves;

		// Token: 0x04000059 RID: 89
		private static readonly IntPtr NativeFieldInfoPtr_emergencyMode;

		// Token: 0x0400005A RID: 90
		private static readonly IntPtr NativeFieldInfoPtr_IntType;

		// Token: 0x0400005B RID: 91
		private static readonly IntPtr NativeFieldInfoPtr_UIntType;

		// Token: 0x0400005C RID: 92
		private static readonly IntPtr NativeFieldInfoPtr_StringType;

		// Token: 0x0400005D RID: 93
		private static readonly IntPtr NativeFieldInfoPtr_FloatType;

		// Token: 0x0400005E RID: 94
		private static readonly IntPtr NativeFieldInfoPtr_DoubleType;

		// Token: 0x0400005F RID: 95
		private static readonly IntPtr NativeFieldInfoPtr_DecimalType;

		// Token: 0x04000060 RID: 96
		private static readonly IntPtr NativeFieldInfoPtr_LongType;

		// Token: 0x04000061 RID: 97
		private static readonly IntPtr NativeFieldInfoPtr_ULongType;

		// Token: 0x04000062 RID: 98
		private static readonly IntPtr NativeFieldInfoPtr_BoolType;

		// Token: 0x04000063 RID: 99
		private static readonly IntPtr NativeFieldInfoPtr_generatedCryptoKey;

		// Token: 0x04000064 RID: 100
		private static readonly IntPtr NativeFieldInfoPtr_migratingFromACTkV1;

		// Token: 0x04000065 RID: 101
		private static readonly IntPtr NativeMethodInfoPtr_set_CryptoKey_Public_Static_set_Void_String_0;

		// Token: 0x04000066 RID: 102
		private static readonly IntPtr NativeMethodInfoPtr_get_CryptoKey_Public_Static_get_String_0;

		// Token: 0x04000067 RID: 103
		private static readonly IntPtr NativeMethodInfoPtr_get_DeviceId_Public_Static_get_String_0;

		// Token: 0x04000068 RID: 104
		private static readonly IntPtr NativeMethodInfoPtr_set_DeviceId_Public_Static_set_Void_String_0;

		// Token: 0x04000069 RID: 105
		private static readonly IntPtr NativeMethodInfoPtr_get_DeviceIdHash_Internal_Static_get_UInt32_0;

		// Token: 0x0400006A RID: 106
		private static readonly IntPtr NativeMethodInfoPtr_add_OnAlterationDetected_Public_Static_add_Void_Action_0;

		// Token: 0x0400006B RID: 107
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnAlterationDetected_Public_Static_rem_Void_Action_0;

		// Token: 0x0400006C RID: 108
		private static readonly IntPtr NativeMethodInfoPtr_add_OnPossibleForeignSavesDetected_Public_Static_add_Void_Action_0;

		// Token: 0x0400006D RID: 109
		private static readonly IntPtr NativeMethodInfoPtr_remove_OnPossibleForeignSavesDetected_Public_Static_rem_Void_Action_0;

		// Token: 0x0400006E RID: 110
		private static readonly IntPtr NativeMethodInfoPtr_ForceLockToDeviceInit_Public_Static_Void_0;

		// Token: 0x0400006F RID: 111
		private static readonly IntPtr NativeMethodInfoPtr_SetRawValue_Public_Static_Void_String_String_0;

		// Token: 0x04000070 RID: 112
		private static readonly IntPtr NativeMethodInfoPtr_GetRawValue_Public_Static_Boolean_String_byref_String_byref_String_0;

		// Token: 0x04000071 RID: 113
		private static readonly IntPtr NativeMethodInfoPtr_HasKey_Public_Static_Boolean_String_0;

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeMethodInfoPtr_DeleteKey_Public_Static_Void_String_0;

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeMethodInfoPtr_DeleteCryptoKey_Public_Static_Void_0;

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeMethodInfoPtr_DeleteAll_Public_Static_Void_0;

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeMethodInfoPtr_Save_Public_Static_Void_0;

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeMethodInfoPtr_SetInt_Public_Static_Void_String_Int32_0;

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeMethodInfoPtr_GetInt_Public_Static_Int32_String_Int32_0;

		// Token: 0x04000078 RID: 120
		private static readonly IntPtr NativeMethodInfoPtr_SetUInt_Public_Static_Void_String_UInt32_0;

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeMethodInfoPtr_GetUInt_Public_Static_UInt32_String_UInt32_0;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeMethodInfoPtr_SetString_Public_Static_Void_String_String_0;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeMethodInfoPtr_GetString_Public_Static_String_String_String_0;

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeMethodInfoPtr_SetFloat_Public_Static_Void_String_Single_0;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeMethodInfoPtr_GetFloat_Public_Static_Single_String_Single_0;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeMethodInfoPtr_SetDouble_Public_Static_Void_String_Double_0;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeMethodInfoPtr_GetDouble_Public_Static_Double_String_Double_0;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeMethodInfoPtr_SetDecimal_Public_Static_Void_String_Decimal_0;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeMethodInfoPtr_GetDecimal_Public_Static_Decimal_String_Decimal_0;

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeMethodInfoPtr_SetLong_Public_Static_Void_String_Int64_0;

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeMethodInfoPtr_GetLong_Public_Static_Int64_String_Int64_0;

		// Token: 0x04000084 RID: 132
		private static readonly IntPtr NativeMethodInfoPtr_SetULong_Public_Static_Void_String_UInt64_0;

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeMethodInfoPtr_GetULong_Public_Static_UInt64_String_UInt64_0;

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeMethodInfoPtr_SetBool_Public_Static_Void_String_Boolean_0;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeMethodInfoPtr_GetBool_Public_Static_Boolean_String_Boolean_0;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeMethodInfoPtr_SetByteArray_Public_Static_Void_String_Il2CppStructArray_1_Byte_0;

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeMethodInfoPtr_GetByteArray_Public_Static_Il2CppStructArray_1_Byte_String_Byte_Int32_0;

		// Token: 0x0400008A RID: 138
		private static readonly IntPtr NativeMethodInfoPtr_EncryptByteArrayValue_Private_Static_String_String_Il2CppStructArray_1_Byte_0;

		// Token: 0x0400008B RID: 139
		private static readonly IntPtr NativeMethodInfoPtr_DecryptByteArrayValue_Private_Static_Il2CppStructArray_1_Byte_String_String_Byte_Int32_0;

		// Token: 0x0400008C RID: 140
		private static readonly IntPtr NativeMethodInfoPtr_ConstructByteArray_Private_Static_Il2CppStructArray_1_Byte_Byte_Int32_0;

		// Token: 0x0400008D RID: 141
		private static readonly IntPtr NativeMethodInfoPtr_SetVector2_Public_Static_Void_String_Vector2_0;

		// Token: 0x0400008E RID: 142
		private static readonly IntPtr NativeMethodInfoPtr_GetVector2_Public_Static_Vector2_String_0;

		// Token: 0x0400008F RID: 143
		private static readonly IntPtr NativeMethodInfoPtr_GetVector2_Public_Static_Vector2_String_Vector2_0;

		// Token: 0x04000090 RID: 144
		private static readonly IntPtr NativeMethodInfoPtr_EncryptVector2Value_Private_Static_String_String_Vector2_0;

		// Token: 0x04000091 RID: 145
		private static readonly IntPtr NativeMethodInfoPtr_DecryptVector2Value_Private_Static_Vector2_String_String_Vector2_0;

		// Token: 0x04000092 RID: 146
		private static readonly IntPtr NativeMethodInfoPtr_SetVector3_Public_Static_Void_String_Vector3_0;

		// Token: 0x04000093 RID: 147
		private static readonly IntPtr NativeMethodInfoPtr_GetVector3_Public_Static_Vector3_String_0;

		// Token: 0x04000094 RID: 148
		private static readonly IntPtr NativeMethodInfoPtr_GetVector3_Public_Static_Vector3_String_Vector3_0;

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeMethodInfoPtr_EncryptVector3Value_Private_Static_String_String_Vector3_0;

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeMethodInfoPtr_DecryptVector3Value_Private_Static_Vector3_String_String_Vector3_0;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeMethodInfoPtr_SetQuaternion_Public_Static_Void_String_Quaternion_0;

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeMethodInfoPtr_GetQuaternion_Public_Static_Quaternion_String_0;

		// Token: 0x04000099 RID: 153
		private static readonly IntPtr NativeMethodInfoPtr_GetQuaternion_Public_Static_Quaternion_String_Quaternion_0;

		// Token: 0x0400009A RID: 154
		private static readonly IntPtr NativeMethodInfoPtr_EncryptQuaternionValue_Private_Static_String_String_Quaternion_0;

		// Token: 0x0400009B RID: 155
		private static readonly IntPtr NativeMethodInfoPtr_DecryptQuaternionValue_Private_Static_Quaternion_String_String_Quaternion_0;

		// Token: 0x0400009C RID: 156
		private static readonly IntPtr NativeMethodInfoPtr_SetColor_Public_Static_Void_String_Color32_0;

		// Token: 0x0400009D RID: 157
		private static readonly IntPtr NativeMethodInfoPtr_GetColor_Public_Static_Color32_String_0;

		// Token: 0x0400009E RID: 158
		private static readonly IntPtr NativeMethodInfoPtr_GetColor_Public_Static_Color32_String_Color32_0;

		// Token: 0x0400009F RID: 159
		private static readonly IntPtr NativeMethodInfoPtr_EncryptColorValue_Private_Static_String_String_UInt32_0;

		// Token: 0x040000A0 RID: 160
		private static readonly IntPtr NativeMethodInfoPtr_SetRect_Public_Static_Void_String_Rect_0;

		// Token: 0x040000A1 RID: 161
		private static readonly IntPtr NativeMethodInfoPtr_GetRect_Public_Static_Rect_String_0;

		// Token: 0x040000A2 RID: 162
		private static readonly IntPtr NativeMethodInfoPtr_GetRect_Public_Static_Rect_String_Rect_0;

		// Token: 0x040000A3 RID: 163
		private static readonly IntPtr NativeMethodInfoPtr_EncryptRectValue_Private_Static_String_String_Rect_0;

		// Token: 0x040000A4 RID: 164
		private static readonly IntPtr NativeMethodInfoPtr_DecryptRectValue_Private_Static_Rect_String_String_Rect_0;

		// Token: 0x040000A5 RID: 165
		private static readonly IntPtr NativeMethodInfoPtr_MigrateFromACTkV1_Public_Static_Boolean_String_String_0;

		// Token: 0x040000A6 RID: 166
		private static readonly IntPtr NativeMethodInfoPtr_EncryptKeyWithACTkV1Algorithm_Public_Static_String_String_String_0;

		// Token: 0x040000A7 RID: 167
		private static readonly IntPtr NativeMethodInfoPtr_SavesTampered_Private_Static_Void_0;

		// Token: 0x040000A8 RID: 168
		private static readonly IntPtr NativeMethodInfoPtr_PossibleForeignSavesDetected_Private_Static_Void_0;

		// Token: 0x040000A9 RID: 169
		private static readonly IntPtr NativeMethodInfoPtr_GetDeviceId_Private_Static_String_0;

		// Token: 0x040000AA RID: 170
		private static readonly IntPtr NativeMethodInfoPtr_GetCryptoKey_Internal_Static_Il2CppStructArray_1_Char_String_0;

		// Token: 0x040000AB RID: 171
		private static readonly IntPtr NativeMethodInfoPtr_EncryptKey_Internal_Static_String_String_0;

		// Token: 0x040000AC RID: 172
		private static readonly IntPtr NativeMethodInfoPtr_EncryptData_Internal_Static_String_String_Il2CppStructArray_1_Byte_DataType_0;

		// Token: 0x040000AD RID: 173
		private static readonly IntPtr NativeMethodInfoPtr_DecryptData_Internal_Static_Il2CppStructArray_1_Byte_String_String_0;

		// Token: 0x040000AE RID: 174
		private static readonly IntPtr NativeMethodInfoPtr_GetRawValueType_Internal_Static_DataType_String_0;

		// Token: 0x040000AF RID: 175
		private static readonly IntPtr NativeMethodInfoPtr_EncryptValue_Internal_Static_String_String_T_0;

		// Token: 0x040000B0 RID: 176
		private static readonly IntPtr NativeMethodInfoPtr_DecryptValue_Internal_Static_T_String_String_T_String_0;

		// Token: 0x040000B1 RID: 177
		private static readonly IntPtr NativeMethodInfoPtr_EncryptDecryptBytes_Private_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_Il2CppStructArray_1_Char_0;

		// Token: 0x040000B2 RID: 178
		private static readonly IntPtr NativeMethodInfoPtr_DecimalToBytes_Private_Static_Il2CppStructArray_1_Byte_Decimal_0;

		// Token: 0x040000B3 RID: 179
		private static readonly IntPtr NativeMethodInfoPtr_BytesToDecimal_Private_Static_Decimal_Il2CppStructArray_1_Byte_0;

		// Token: 0x040000B4 RID: 180
		private static readonly IntPtr NativeMethodInfoPtr_GetEncryptedPrefsString_Private_Static_String_String_String_0;

		// Token: 0x040000B5 RID: 181
		private static readonly IntPtr NativeMethodInfoPtr_CalculateChecksum_Private_Static_UInt32_String_0;

		// Token: 0x040000B6 RID: 182
		private static readonly IntPtr NativeMethodInfoPtr_DecodeColor_Private_Static_Color32_UInt32_0;

		// Token: 0x040000B7 RID: 183
		private static readonly IntPtr NativeMethodInfoPtr_MigrateFromACTkV1Internal_Private_Static_Boolean_String_String_0;

		// Token: 0x040000B8 RID: 184
		private static readonly IntPtr NativeMethodInfoPtr_SetMigrationMode_Private_Static_Void_Boolean_0;

		// Token: 0x040000B9 RID: 185
		private static readonly IntPtr NativeMethodInfoPtr_EncryptDecryptBytesObsolete_Private_Static_Il2CppStructArray_1_Byte_Il2CppStructArray_1_Byte_Int32_String_0;

		// Token: 0x0200000A RID: 10
		public enum DataType : byte
		{
			// Token: 0x040000BB RID: 187
			Unknown,
			// Token: 0x040000BC RID: 188
			Int = 5,
			// Token: 0x040000BD RID: 189
			UInt = 10,
			// Token: 0x040000BE RID: 190
			String = 15,
			// Token: 0x040000BF RID: 191
			Float = 20,
			// Token: 0x040000C0 RID: 192
			Double = 25,
			// Token: 0x040000C1 RID: 193
			Decimal = 27,
			// Token: 0x040000C2 RID: 194
			Long = 30,
			// Token: 0x040000C3 RID: 195
			ULong = 32,
			// Token: 0x040000C4 RID: 196
			Bool = 35,
			// Token: 0x040000C5 RID: 197
			ByteArray = 40,
			// Token: 0x040000C6 RID: 198
			Vector2 = 45,
			// Token: 0x040000C7 RID: 199
			Vector3 = 50,
			// Token: 0x040000C8 RID: 200
			Quaternion = 55,
			// Token: 0x040000C9 RID: 201
			Color = 60,
			// Token: 0x040000CA RID: 202
			Rect = 65
		}

		// Token: 0x0200000B RID: 11
		public enum DeviceLockLevel : byte
		{
			// Token: 0x040000CC RID: 204
			None,
			// Token: 0x040000CD RID: 205
			Soft,
			// Token: 0x040000CE RID: 206
			Strict
		}

		// Token: 0x0200000C RID: 12
		private sealed class MethodInfoStoreGeneric_EncryptValue_Internal_Static_String_String_T_0<T>
		{
			// Token: 0x040000CF RID: 207
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ObscuredPrefs.NativeMethodInfoPtr_EncryptValue_Internal_Static_String_String_T_0, Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}

		// Token: 0x0200000D RID: 13
		private sealed class MethodInfoStoreGeneric_DecryptValue_Internal_Static_T_String_String_T_String_0<T>
		{
			// Token: 0x040000D0 RID: 208
			internal static IntPtr Pointer = IL2CPP.il2cpp_method_get_from_reflection(IL2CPP.Il2CppObjectBaseToPtrNotNull(new MethodInfo(IL2CPP.il2cpp_method_get_object(ObscuredPrefs.NativeMethodInfoPtr_DecryptValue_Internal_Static_T_String_String_T_String_0, Il2CppClassPointerStore<ObscuredPrefs>.NativeClassPtr)).MakeGenericMethod(new Il2CppReferenceArray<Type>(new Type[] { Type.internal_from_handle(IL2CPP.il2cpp_class_get_type(Il2CppClassPointerStore<T>.NativeClassPtr)) }))));
		}
	}
}
