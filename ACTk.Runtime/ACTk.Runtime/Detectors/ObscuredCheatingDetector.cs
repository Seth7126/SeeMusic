using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;

namespace CodeStage.AntiCheat.Detectors
{
	// Token: 0x02000039 RID: 57
	public class ObscuredCheatingDetector : ACTkDetectorBase<ObscuredCheatingDetector>
	{
		// Token: 0x060004C2 RID: 1218 RVA: 0x0001CF7C File Offset: 0x0001B17C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098628, XrefRangeEnd = 1098631, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredCheatingDetector AddToSceneOrGetExisting()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredCheatingDetector.NativeMethodInfoPtr_AddToSceneOrGetExisting_Public_Static_ObscuredCheatingDetector_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObscuredCheatingDetector>(intPtr3) : null;
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x0001CFC4 File Offset: 0x0001B1C4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098631, XrefRangeEnd = 1098645, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredCheatingDetector StartDetection()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredCheatingDetector.NativeMethodInfoPtr_StartDetection_Public_Static_ObscuredCheatingDetector_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObscuredCheatingDetector>(intPtr3) : null;
		}

		// Token: 0x060004C4 RID: 1220 RVA: 0x0001D00C File Offset: 0x0001B20C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098645, XrefRangeEnd = 1098650, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static ObscuredCheatingDetector StartDetection(Action callback)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredCheatingDetector.NativeMethodInfoPtr_StartDetection_Public_Static_ObscuredCheatingDetector_Action_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObscuredCheatingDetector>(intPtr3) : null;
			}
		}

		// Token: 0x060004C5 RID: 1221 RVA: 0x0001D06C File Offset: 0x0001B26C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098650, XrefRangeEnd = 1098661, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void StopDetection()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredCheatingDetector.NativeMethodInfoPtr_StopDetection_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x0001D0A0 File Offset: 0x0001B2A0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098661, XrefRangeEnd = 1098672, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void Dispose()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredCheatingDetector.NativeMethodInfoPtr_Dispose_Public_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x0001D0D4 File Offset: 0x0001B2D4
		public unsafe static bool ExistsAndIsRunning
		{
			[CallerCount(146)]
			[CachedScanResults(RefRangeStart = 1098677, RefRangeEnd = 1098823, XrefRangeStart = 1098672, XrefRangeEnd = 1098677, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredCheatingDetector.NativeMethodInfoPtr_get_ExistsAndIsRunning_Internal_Static_get_Boolean_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x0001D118 File Offset: 0x0001B318
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098823, XrefRangeEnd = 1098826, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObscuredCheatingDetector()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObscuredCheatingDetector>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredCheatingDetector.NativeMethodInfoPtr__ctor_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004C9 RID: 1225 RVA: 0x0001D164 File Offset: 0x0001B364
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1098840, RefRangeEnd = 1098842, XrefRangeStart = 1098826, XrefRangeEnd = 1098840, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObscuredCheatingDetector StartDetectionInternal(Action callback)
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = IL2CPP.Il2CppObjectBaseToPtr(callback);
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredCheatingDetector.NativeMethodInfoPtr_StartDetectionInternal_Private_ObscuredCheatingDetector_Action_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<ObscuredCheatingDetector>(intPtr3) : null;
			}
		}

		// Token: 0x060004CA RID: 1226 RVA: 0x0001D1D4 File Offset: 0x0001B3D4
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098842, XrefRangeEnd = 1098843, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override void StartDetectionAutomatically()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObscuredCheatingDetector.NativeMethodInfoPtr_StartDetectionAutomatically_Protected_Virtual_Void_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060004CB RID: 1227 RVA: 0x0001D224 File Offset: 0x0001B424
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1098843, XrefRangeEnd = 1098845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe override string GetComponentName()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(IL2CPP.il2cpp_object_get_virtual_method(IL2CPP.Il2CppObjectBaseToPtr(this), ObscuredCheatingDetector.NativeMethodInfoPtr_GetComponentName_Protected_Virtual_String_0), IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return IL2CPP.Il2CppStringToManaged(intPtr);
		}

		// Token: 0x060004CC RID: 1228 RVA: 0x0001D27C File Offset: 0x0001B47C
		// Note: this type is marked as 'beforefieldinit'.
		static ObscuredCheatingDetector()
		{
			Il2CppClassPointerStore<ObscuredCheatingDetector>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Runtime.dll", "CodeStage.AntiCheat.Detectors", "ObscuredCheatingDetector");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObscuredCheatingDetector>.NativeClassPtr);
			ObscuredCheatingDetector.NativeFieldInfoPtr_ComponentName = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredCheatingDetector>.NativeClassPtr, "ComponentName");
			ObscuredCheatingDetector.NativeFieldInfoPtr_FinalLogPrefix = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredCheatingDetector>.NativeClassPtr, "FinalLogPrefix");
			ObscuredCheatingDetector.NativeFieldInfoPtr_doubleEpsilon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredCheatingDetector>.NativeClassPtr, "doubleEpsilon");
			ObscuredCheatingDetector.NativeFieldInfoPtr_floatEpsilon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredCheatingDetector>.NativeClassPtr, "floatEpsilon");
			ObscuredCheatingDetector.NativeFieldInfoPtr_vector2Epsilon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredCheatingDetector>.NativeClassPtr, "vector2Epsilon");
			ObscuredCheatingDetector.NativeFieldInfoPtr_vector3Epsilon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredCheatingDetector>.NativeClassPtr, "vector3Epsilon");
			ObscuredCheatingDetector.NativeFieldInfoPtr_quaternionEpsilon = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredCheatingDetector>.NativeClassPtr, "quaternionEpsilon");
			ObscuredCheatingDetector.NativeMethodInfoPtr_AddToSceneOrGetExisting_Public_Static_ObscuredCheatingDetector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredCheatingDetector>.NativeClassPtr, 100664217);
			ObscuredCheatingDetector.NativeMethodInfoPtr_StartDetection_Public_Static_ObscuredCheatingDetector_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredCheatingDetector>.NativeClassPtr, 100664218);
			ObscuredCheatingDetector.NativeMethodInfoPtr_StartDetection_Public_Static_ObscuredCheatingDetector_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredCheatingDetector>.NativeClassPtr, 100664219);
			ObscuredCheatingDetector.NativeMethodInfoPtr_StopDetection_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredCheatingDetector>.NativeClassPtr, 100664220);
			ObscuredCheatingDetector.NativeMethodInfoPtr_Dispose_Public_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredCheatingDetector>.NativeClassPtr, 100664221);
			ObscuredCheatingDetector.NativeMethodInfoPtr_get_ExistsAndIsRunning_Internal_Static_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredCheatingDetector>.NativeClassPtr, 100664222);
			ObscuredCheatingDetector.NativeMethodInfoPtr__ctor_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredCheatingDetector>.NativeClassPtr, 100664223);
			ObscuredCheatingDetector.NativeMethodInfoPtr_StartDetectionInternal_Private_ObscuredCheatingDetector_Action_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredCheatingDetector>.NativeClassPtr, 100664224);
			ObscuredCheatingDetector.NativeMethodInfoPtr_StartDetectionAutomatically_Protected_Virtual_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredCheatingDetector>.NativeClassPtr, 100664225);
			ObscuredCheatingDetector.NativeMethodInfoPtr_GetComponentName_Protected_Virtual_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredCheatingDetector>.NativeClassPtr, 100664226);
		}

		// Token: 0x060004CD RID: 1229 RVA: 0x0001D400 File Offset: 0x0001B600
		public ObscuredCheatingDetector(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060004CE RID: 1230 RVA: 0x0001D40C File Offset: 0x0001B60C
		// (set) Token: 0x060004CF RID: 1231 RVA: 0x0001D42C File Offset: 0x0001B62C
		public unsafe static string ComponentName
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredCheatingDetector.NativeFieldInfoPtr_ComponentName, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredCheatingDetector.NativeFieldInfoPtr_ComponentName, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060004D0 RID: 1232 RVA: 0x0001D444 File Offset: 0x0001B644
		// (set) Token: 0x060004D1 RID: 1233 RVA: 0x0001D464 File Offset: 0x0001B664
		public unsafe static string FinalLogPrefix
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(ObscuredCheatingDetector.NativeFieldInfoPtr_FinalLogPrefix, (void*)(&intPtr));
				return IL2CPP.Il2CppStringToManaged(intPtr);
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(ObscuredCheatingDetector.NativeFieldInfoPtr_FinalLogPrefix, IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060004D2 RID: 1234 RVA: 0x0001D47C File Offset: 0x0001B67C
		// (set) Token: 0x060004D3 RID: 1235 RVA: 0x0001D4A4 File Offset: 0x0001B6A4
		public unsafe double doubleEpsilon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredCheatingDetector.NativeFieldInfoPtr_doubleEpsilon);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredCheatingDetector.NativeFieldInfoPtr_doubleEpsilon)) = value;
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060004D4 RID: 1236 RVA: 0x0001D4C8 File Offset: 0x0001B6C8
		// (set) Token: 0x060004D5 RID: 1237 RVA: 0x0001D4F0 File Offset: 0x0001B6F0
		public unsafe float floatEpsilon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredCheatingDetector.NativeFieldInfoPtr_floatEpsilon);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredCheatingDetector.NativeFieldInfoPtr_floatEpsilon)) = value;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x0001D514 File Offset: 0x0001B714
		// (set) Token: 0x060004D7 RID: 1239 RVA: 0x0001D53C File Offset: 0x0001B73C
		public unsafe float vector2Epsilon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredCheatingDetector.NativeFieldInfoPtr_vector2Epsilon);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredCheatingDetector.NativeFieldInfoPtr_vector2Epsilon)) = value;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060004D8 RID: 1240 RVA: 0x0001D560 File Offset: 0x0001B760
		// (set) Token: 0x060004D9 RID: 1241 RVA: 0x0001D588 File Offset: 0x0001B788
		public unsafe float vector3Epsilon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredCheatingDetector.NativeFieldInfoPtr_vector3Epsilon);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredCheatingDetector.NativeFieldInfoPtr_vector3Epsilon)) = value;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060004DA RID: 1242 RVA: 0x0001D5AC File Offset: 0x0001B7AC
		// (set) Token: 0x060004DB RID: 1243 RVA: 0x0001D5D4 File Offset: 0x0001B7D4
		public unsafe float quaternionEpsilon
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredCheatingDetector.NativeFieldInfoPtr_quaternionEpsilon);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredCheatingDetector.NativeFieldInfoPtr_quaternionEpsilon)) = value;
			}
		}

		// Token: 0x040004F1 RID: 1265
		private static readonly IntPtr NativeFieldInfoPtr_ComponentName;

		// Token: 0x040004F2 RID: 1266
		private static readonly IntPtr NativeFieldInfoPtr_FinalLogPrefix;

		// Token: 0x040004F3 RID: 1267
		private static readonly IntPtr NativeFieldInfoPtr_doubleEpsilon;

		// Token: 0x040004F4 RID: 1268
		private static readonly IntPtr NativeFieldInfoPtr_floatEpsilon;

		// Token: 0x040004F5 RID: 1269
		private static readonly IntPtr NativeFieldInfoPtr_vector2Epsilon;

		// Token: 0x040004F6 RID: 1270
		private static readonly IntPtr NativeFieldInfoPtr_vector3Epsilon;

		// Token: 0x040004F7 RID: 1271
		private static readonly IntPtr NativeFieldInfoPtr_quaternionEpsilon;

		// Token: 0x040004F8 RID: 1272
		private static readonly IntPtr NativeMethodInfoPtr_AddToSceneOrGetExisting_Public_Static_ObscuredCheatingDetector_0;

		// Token: 0x040004F9 RID: 1273
		private static readonly IntPtr NativeMethodInfoPtr_StartDetection_Public_Static_ObscuredCheatingDetector_0;

		// Token: 0x040004FA RID: 1274
		private static readonly IntPtr NativeMethodInfoPtr_StartDetection_Public_Static_ObscuredCheatingDetector_Action_0;

		// Token: 0x040004FB RID: 1275
		private static readonly IntPtr NativeMethodInfoPtr_StopDetection_Public_Static_Void_0;

		// Token: 0x040004FC RID: 1276
		private static readonly IntPtr NativeMethodInfoPtr_Dispose_Public_Static_Void_0;

		// Token: 0x040004FD RID: 1277
		private static readonly IntPtr NativeMethodInfoPtr_get_ExistsAndIsRunning_Internal_Static_get_Boolean_0;

		// Token: 0x040004FE RID: 1278
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Private_Void_0;

		// Token: 0x040004FF RID: 1279
		private static readonly IntPtr NativeMethodInfoPtr_StartDetectionInternal_Private_ObscuredCheatingDetector_Action_0;

		// Token: 0x04000500 RID: 1280
		private static readonly IntPtr NativeMethodInfoPtr_StartDetectionAutomatically_Protected_Virtual_Void_0;

		// Token: 0x04000501 RID: 1281
		private static readonly IntPtr NativeMethodInfoPtr_GetComponentName_Protected_Virtual_String_0;
	}
}
