using System;
using CodeStage.AntiCheat.Storage;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace CodeStage.AntiCheat.Examples
{
	// Token: 0x0200000B RID: 11
	public class ObscuredPrefsExamples : MonoBehaviour
	{
		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00004950 File Offset: 0x00002B50
		// (set) Token: 0x060000AE RID: 174 RVA: 0x000049A0 File Offset: 0x00002BA0
		public unsafe bool PreservePlayerPrefs
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157401, XrefRangeEnd = 1157405, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefsExamples.NativeMethodInfoPtr_get_PreservePlayerPrefs_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157405, XrefRangeEnd = 1157409, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefsExamples.NativeMethodInfoPtr_set_PreservePlayerPrefs_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000AF RID: 175 RVA: 0x000049F4 File Offset: 0x00002BF4
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x00004A44 File Offset: 0x00002C44
		public unsafe bool EmergencyMode
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157409, XrefRangeEnd = 1157413, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefsExamples.NativeMethodInfoPtr_get_EmergencyMode_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157413, XrefRangeEnd = 1157417, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefsExamples.NativeMethodInfoPtr_set_EmergencyMode_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00004A98 File Offset: 0x00002C98
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x00004AE8 File Offset: 0x00002CE8
		public unsafe bool ReadForeignSaves
		{
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157417, XrefRangeEnd = 1157421, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefsExamples.NativeMethodInfoPtr_get_ReadForeignSaves_Internal_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157421, XrefRangeEnd = 1157425, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefsExamples.NativeMethodInfoPtr_set_ReadForeignSaves_Internal_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00004B3C File Offset: 0x00002D3C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157425, XrefRangeEnd = 1157442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefsExamples.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00004B80 File Offset: 0x00002D80
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157442, XrefRangeEnd = 1157453, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefsExamples.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x00004BC4 File Offset: 0x00002DC4
		[CallerCount(0)]
		public unsafe void SavesAlterationDetected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefsExamples.NativeMethodInfoPtr_SavesAlterationDetected_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x00004C08 File Offset: 0x00002E08
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 575454, RefRangeEnd = 575455, XrefRangeStart = 575454, XrefRangeEnd = 575455, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ForeignSavesDetected()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefsExamples.NativeMethodInfoPtr_ForeignSavesDetected_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B7 RID: 183 RVA: 0x00004C4C File Offset: 0x00002E4C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1157481, RefRangeEnd = 1157483, XrefRangeStart = 1157453, XrefRangeEnd = 1157481, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadRegularPrefs()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefsExamples.NativeMethodInfoPtr_LoadRegularPrefs_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x00004C90 File Offset: 0x00002E90
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157483, XrefRangeEnd = 1157495, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveRegularPrefs()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefsExamples.NativeMethodInfoPtr_SaveRegularPrefs_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00004CD4 File Offset: 0x00002ED4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1157505, RefRangeEnd = 1157506, XrefRangeStart = 1157495, XrefRangeEnd = 1157505, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeleteRegularPrefs()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefsExamples.NativeMethodInfoPtr_DeleteRegularPrefs_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000BA RID: 186 RVA: 0x00004D18 File Offset: 0x00002F18
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157506, XrefRangeEnd = 1157510, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LockObscuredPrefsToDevice(ObscuredPrefs.DeviceLockLevel level)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref level;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefsExamples.NativeMethodInfoPtr_LockObscuredPrefsToDevice_Internal_Void_DeviceLockLevel_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000BB RID: 187 RVA: 0x00004D6C File Offset: 0x00002F6C
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1157679, RefRangeEnd = 1157681, XrefRangeStart = 1157510, XrefRangeEnd = 1157679, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void LoadObscuredPrefs()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefsExamples.NativeMethodInfoPtr_LoadObscuredPrefs_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000BC RID: 188 RVA: 0x00004DB0 File Offset: 0x00002FB0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1157739, RefRangeEnd = 1157740, XrefRangeStart = 1157681, XrefRangeEnd = 1157739, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SaveObscuredPrefs()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefsExamples.NativeMethodInfoPtr_SaveObscuredPrefs_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000BD RID: 189 RVA: 0x00004DF4 File Offset: 0x00002FF4
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1157783, RefRangeEnd = 1157785, XrefRangeStart = 1157740, XrefRangeEnd = 1157783, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void DeleteObscuredPrefs()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefsExamples.NativeMethodInfoPtr_DeleteObscuredPrefs_Internal_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000BE RID: 190 RVA: 0x00004E38 File Offset: 0x00003038
		[CallerCount(14744)]
		[CachedScanResults(RefRangeStart = 4798, RefRangeEnd = 19542, XrefRangeStart = 4798, XrefRangeEnd = 19542, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void MigrateFromV1()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefsExamples.NativeMethodInfoPtr_MigrateFromV1_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00004E7C File Offset: 0x0000307C
		[CallerCount(28)]
		[CachedScanResults(RefRangeStart = 2610, RefRangeEnd = 2638, XrefRangeStart = 2610, XrefRangeEnd = 2638, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObscuredPrefsExamples()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredPrefsExamples.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00004EC8 File Offset: 0x000030C8
		// Note: this type is marked as 'beforefieldinit'.
		static ObscuredPrefsExamples()
		{
			Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Examples.Runtime.dll", "CodeStage.AntiCheat.Examples", "ObscuredPrefsExamples");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr);
			ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, "PrefsString");
			ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsInt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, "PrefsInt");
			ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsFloat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, "PrefsFloat");
			ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsBool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, "PrefsBool");
			ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsUint = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, "PrefsUint");
			ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsLong = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, "PrefsLong");
			ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsDouble = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, "PrefsDouble");
			ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsVector2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, "PrefsVector2");
			ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsVector3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, "PrefsVector3");
			ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsQuaternion = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, "PrefsQuaternion");
			ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsRect = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, "PrefsRect");
			ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsColor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, "PrefsColor");
			ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsByteArray = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, "PrefsByteArray");
			ObscuredPrefsExamples.NativeFieldInfoPtr_regularPrefs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, "regularPrefs");
			ObscuredPrefsExamples.NativeFieldInfoPtr_obscuredPrefs = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, "obscuredPrefs");
			ObscuredPrefsExamples.NativeFieldInfoPtr_savesAlterationDetected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, "savesAlterationDetected");
			ObscuredPrefsExamples.NativeFieldInfoPtr_foreignSavesDetected = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, "foreignSavesDetected");
			ObscuredPrefsExamples.NativeMethodInfoPtr_get_PreservePlayerPrefs_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, 100663354);
			ObscuredPrefsExamples.NativeMethodInfoPtr_set_PreservePlayerPrefs_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, 100663355);
			ObscuredPrefsExamples.NativeMethodInfoPtr_get_EmergencyMode_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, 100663356);
			ObscuredPrefsExamples.NativeMethodInfoPtr_set_EmergencyMode_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, 100663357);
			ObscuredPrefsExamples.NativeMethodInfoPtr_get_ReadForeignSaves_Internal_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, 100663358);
			ObscuredPrefsExamples.NativeMethodInfoPtr_set_ReadForeignSaves_Internal_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, 100663359);
			ObscuredPrefsExamples.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, 100663360);
			ObscuredPrefsExamples.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, 100663361);
			ObscuredPrefsExamples.NativeMethodInfoPtr_SavesAlterationDetected_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, 100663362);
			ObscuredPrefsExamples.NativeMethodInfoPtr_ForeignSavesDetected_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, 100663363);
			ObscuredPrefsExamples.NativeMethodInfoPtr_LoadRegularPrefs_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, 100663364);
			ObscuredPrefsExamples.NativeMethodInfoPtr_SaveRegularPrefs_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, 100663365);
			ObscuredPrefsExamples.NativeMethodInfoPtr_DeleteRegularPrefs_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, 100663366);
			ObscuredPrefsExamples.NativeMethodInfoPtr_LockObscuredPrefsToDevice_Internal_Void_DeviceLockLevel_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, 100663367);
			ObscuredPrefsExamples.NativeMethodInfoPtr_LoadObscuredPrefs_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, 100663368);
			ObscuredPrefsExamples.NativeMethodInfoPtr_SaveObscuredPrefs_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, 100663369);
			ObscuredPrefsExamples.NativeMethodInfoPtr_DeleteObscuredPrefs_Internal_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, 100663370);
			ObscuredPrefsExamples.NativeMethodInfoPtr_MigrateFromV1_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, 100663371);
			ObscuredPrefsExamples.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredPrefsExamples>.NativeClassPtr, 100663372);
		}

		// Token: 0x060000C1 RID: 193 RVA: 0x00002448 File Offset: 0x00000648
		public ObscuredPrefsExamples(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000C2 RID: 194 RVA: 0x000051C8 File Offset: 0x000033C8
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x000051E8 File Offset: 0x000033E8
		public unsafe static string PrefsString
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsString, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsString, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000C4 RID: 196 RVA: 0x00005200 File Offset: 0x00003400
		// (set) Token: 0x060000C5 RID: 197 RVA: 0x00005220 File Offset: 0x00003420
		public unsafe static string PrefsInt
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsInt, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsInt, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00005238 File Offset: 0x00003438
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x00005258 File Offset: 0x00003458
		public unsafe static string PrefsFloat
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsFloat, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsFloat, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00005270 File Offset: 0x00003470
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x00005290 File Offset: 0x00003490
		public unsafe static string PrefsBool
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsBool, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsBool, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000CA RID: 202 RVA: 0x000052A8 File Offset: 0x000034A8
		// (set) Token: 0x060000CB RID: 203 RVA: 0x000052C8 File Offset: 0x000034C8
		public unsafe static string PrefsUint
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsUint, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsUint, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000CC RID: 204 RVA: 0x000052E0 File Offset: 0x000034E0
		// (set) Token: 0x060000CD RID: 205 RVA: 0x00005300 File Offset: 0x00003500
		public unsafe static string PrefsLong
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsLong, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsLong, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000CE RID: 206 RVA: 0x00005318 File Offset: 0x00003518
		// (set) Token: 0x060000CF RID: 207 RVA: 0x00005338 File Offset: 0x00003538
		public unsafe static string PrefsDouble
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsDouble, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsDouble, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x00005350 File Offset: 0x00003550
		// (set) Token: 0x060000D1 RID: 209 RVA: 0x00005370 File Offset: 0x00003570
		public unsafe static string PrefsVector2
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsVector2, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsVector2, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00005388 File Offset: 0x00003588
		// (set) Token: 0x060000D3 RID: 211 RVA: 0x000053A8 File Offset: 0x000035A8
		public unsafe static string PrefsVector3
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsVector3, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsVector3, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x000053C0 File Offset: 0x000035C0
		// (set) Token: 0x060000D5 RID: 213 RVA: 0x000053E0 File Offset: 0x000035E0
		public unsafe static string PrefsQuaternion
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsQuaternion, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsQuaternion, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x000053F8 File Offset: 0x000035F8
		// (set) Token: 0x060000D7 RID: 215 RVA: 0x00005418 File Offset: 0x00003618
		public unsafe static string PrefsRect
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsRect, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsRect, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x00005430 File Offset: 0x00003630
		// (set) Token: 0x060000D9 RID: 217 RVA: 0x00005450 File Offset: 0x00003650
		public unsafe static string PrefsColor
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsColor, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsColor, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00005468 File Offset: 0x00003668
		// (set) Token: 0x060000DB RID: 219 RVA: 0x00005488 File Offset: 0x00003688
		public unsafe static string PrefsByteArray
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsByteArray, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredPrefsExamples.NativeFieldInfoPtr_PrefsByteArray, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000DC RID: 220 RVA: 0x000054A0 File Offset: 0x000036A0
		// (set) Token: 0x060000DD RID: 221 RVA: 0x000054C9 File Offset: 0x000036C9
		public unsafe string regularPrefs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredPrefsExamples.NativeFieldInfoPtr_regularPrefs);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredPrefsExamples.NativeFieldInfoPtr_regularPrefs), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000DE RID: 222 RVA: 0x000054F0 File Offset: 0x000036F0
		// (set) Token: 0x060000DF RID: 223 RVA: 0x00005519 File Offset: 0x00003719
		public unsafe string obscuredPrefs
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredPrefsExamples.NativeFieldInfoPtr_obscuredPrefs);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredPrefsExamples.NativeFieldInfoPtr_obscuredPrefs), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x00005540 File Offset: 0x00003740
		// (set) Token: 0x060000E1 RID: 225 RVA: 0x00005568 File Offset: 0x00003768
		public unsafe bool savesAlterationDetected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredPrefsExamples.NativeFieldInfoPtr_savesAlterationDetected);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredPrefsExamples.NativeFieldInfoPtr_savesAlterationDetected)) = value;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x0000558C File Offset: 0x0000378C
		// (set) Token: 0x060000E3 RID: 227 RVA: 0x000055B4 File Offset: 0x000037B4
		public unsafe bool foreignSavesDetected
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredPrefsExamples.NativeFieldInfoPtr_foreignSavesDetected);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredPrefsExamples.NativeFieldInfoPtr_foreignSavesDetected)) = value;
			}
		}

		// Token: 0x04000070 RID: 112
		private static readonly IntPtr NativeFieldInfoPtr_PrefsString;

		// Token: 0x04000071 RID: 113
		private static readonly IntPtr NativeFieldInfoPtr_PrefsInt;

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeFieldInfoPtr_PrefsFloat;

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeFieldInfoPtr_PrefsBool;

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeFieldInfoPtr_PrefsUint;

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeFieldInfoPtr_PrefsLong;

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeFieldInfoPtr_PrefsDouble;

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeFieldInfoPtr_PrefsVector2;

		// Token: 0x04000078 RID: 120
		private static readonly IntPtr NativeFieldInfoPtr_PrefsVector3;

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeFieldInfoPtr_PrefsQuaternion;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeFieldInfoPtr_PrefsRect;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeFieldInfoPtr_PrefsColor;

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeFieldInfoPtr_PrefsByteArray;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeFieldInfoPtr_regularPrefs;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeFieldInfoPtr_obscuredPrefs;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeFieldInfoPtr_savesAlterationDetected;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeFieldInfoPtr_foreignSavesDetected;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeMethodInfoPtr_get_PreservePlayerPrefs_Internal_get_Boolean_0;

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeMethodInfoPtr_set_PreservePlayerPrefs_Internal_set_Void_Boolean_0;

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeMethodInfoPtr_get_EmergencyMode_Internal_get_Boolean_0;

		// Token: 0x04000084 RID: 132
		private static readonly IntPtr NativeMethodInfoPtr_set_EmergencyMode_Internal_set_Void_Boolean_0;

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeMethodInfoPtr_get_ReadForeignSaves_Internal_get_Boolean_0;

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeMethodInfoPtr_set_ReadForeignSaves_Internal_set_Void_Boolean_0;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeMethodInfoPtr_SavesAlterationDetected_Private_Void_0;

		// Token: 0x0400008A RID: 138
		private static readonly IntPtr NativeMethodInfoPtr_ForeignSavesDetected_Private_Void_0;

		// Token: 0x0400008B RID: 139
		private static readonly IntPtr NativeMethodInfoPtr_LoadRegularPrefs_Internal_Void_0;

		// Token: 0x0400008C RID: 140
		private static readonly IntPtr NativeMethodInfoPtr_SaveRegularPrefs_Internal_Void_0;

		// Token: 0x0400008D RID: 141
		private static readonly IntPtr NativeMethodInfoPtr_DeleteRegularPrefs_Internal_Void_0;

		// Token: 0x0400008E RID: 142
		private static readonly IntPtr NativeMethodInfoPtr_LockObscuredPrefsToDevice_Internal_Void_DeviceLockLevel_0;

		// Token: 0x0400008F RID: 143
		private static readonly IntPtr NativeMethodInfoPtr_LoadObscuredPrefs_Internal_Void_0;

		// Token: 0x04000090 RID: 144
		private static readonly IntPtr NativeMethodInfoPtr_SaveObscuredPrefs_Internal_Void_0;

		// Token: 0x04000091 RID: 145
		private static readonly IntPtr NativeMethodInfoPtr_DeleteObscuredPrefs_Internal_Void_0;

		// Token: 0x04000092 RID: 146
		private static readonly IntPtr NativeMethodInfoPtr_MigrateFromV1_Private_Void_0;

		// Token: 0x04000093 RID: 147
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
