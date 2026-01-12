using System;
using System.Runtime.InteropServices;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppSystem;

namespace UnityEngine
{
	// Token: 0x02000530 RID: 1328
	public static class Random : Object
	{
		// Token: 0x06001B9E RID: 7070 RVA: 0x00056960 File Offset: 0x00054B60
		[CallerCount(4)]
		[CachedScanResults(RefRangeStart = 777164, RefRangeEnd = 777168, XrefRangeStart = 777162, XrefRangeEnd = 777164, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void InitState(int seed)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref seed;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Random.NativeMethodInfoPtr_InitState_Public_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x06001B9F RID: 7071 RVA: 0x000569A8 File Offset: 0x00054BA8
		// (set) Token: 0x06001BA0 RID: 7072 RVA: 0x000569EC File Offset: 0x00054BEC
		public unsafe static Random.State state
		{
			[CallerCount(3)]
			[CachedScanResults(RefRangeStart = 777170, RefRangeEnd = 777173, XrefRangeStart = 777168, XrefRangeEnd = 777170, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Random.NativeMethodInfoPtr_get_state_Public_Static_get_State_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(4)]
			[CachedScanResults(RefRangeStart = 777175, RefRangeEnd = 777179, XrefRangeStart = 777173, XrefRangeEnd = 777175, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Random.NativeMethodInfoPtr_set_state_Public_Static_set_Void_State_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x06001BA1 RID: 7073 RVA: 0x00056A34 File Offset: 0x00054C34
		[CallerCount(243)]
		[CachedScanResults(RefRangeStart = 777181, RefRangeEnd = 777424, XrefRangeStart = 777179, XrefRangeEnd = 777181, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static float Range(float minInclusive, float maxInclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref minInclusive;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxInclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Random.NativeMethodInfoPtr_Range_Public_Static_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001BA2 RID: 7074 RVA: 0x00056A9C File Offset: 0x00054C9C
		[CallerCount(33)]
		[CachedScanResults(RefRangeStart = 777426, RefRangeEnd = 777459, XrefRangeStart = 777424, XrefRangeEnd = 777426, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int Range(int minInclusive, int maxExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref minInclusive;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Random.NativeMethodInfoPtr_Range_Public_Static_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001BA3 RID: 7075 RVA: 0x00056B04 File Offset: 0x00054D04
		[CallerCount(33)]
		[CachedScanResults(RefRangeStart = 777426, RefRangeEnd = 777459, XrefRangeStart = 777426, XrefRangeEnd = 777459, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static int RandomRangeInt(int minInclusive, int maxExclusive)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref minInclusive;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref maxExclusive;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Random.NativeMethodInfoPtr_RandomRangeInt_Private_Static_Int32_Int32_Int32_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x06001BA4 RID: 7076 RVA: 0x00056B6C File Offset: 0x00054D6C
		public unsafe static float value
		{
			[CallerCount(13)]
			[CachedScanResults(RefRangeStart = 777461, RefRangeEnd = 777474, XrefRangeStart = 777459, XrefRangeEnd = 777461, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Random.NativeMethodInfoPtr_get_value_Public_Static_get_Single_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x06001BA5 RID: 7077 RVA: 0x00056BB0 File Offset: 0x00054DB0
		public unsafe static Vector3 insideUnitSphere
		{
			[CallerCount(2)]
			[CachedScanResults(RefRangeStart = 777476, RefRangeEnd = 777478, XrefRangeStart = 777474, XrefRangeEnd = 777476, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Random.NativeMethodInfoPtr_get_insideUnitSphere_Public_Static_get_Vector3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x06001BA6 RID: 7078 RVA: 0x00056BF4 File Offset: 0x00054DF4
		public unsafe static Quaternion rotation
		{
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 777480, RefRangeEnd = 777481, XrefRangeStart = 777478, XrefRangeEnd = 777480, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Random.NativeMethodInfoPtr_get_rotation_Public_Static_get_Quaternion_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
		}

		// Token: 0x06001BA7 RID: 7079 RVA: 0x00056C38 File Offset: 0x00054E38
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 777494, RefRangeEnd = 777495, XrefRangeStart = 777481, XrefRangeEnd = 777494, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static Color ColorHSV(float hueMin, float hueMax, float saturationMin, float saturationMax, float valueMin, float valueMax, float alphaMin, float alphaMax)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)8) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref hueMin;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref hueMax;
			ptr[checked(unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref saturationMin;
			ptr[checked(unchecked((UIntPtr)3) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref saturationMax;
			ptr[checked(unchecked((UIntPtr)4) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref valueMin;
			ptr[checked(unchecked((UIntPtr)5) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref valueMax;
			ptr[checked(unchecked((UIntPtr)6) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alphaMin;
			ptr[checked(unchecked((UIntPtr)7) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = ref alphaMax;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Random.NativeMethodInfoPtr_ColorHSV_Public_Static_Color_Single_Single_Single_Single_Single_Single_Single_Single_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x06001BA8 RID: 7080 RVA: 0x00056D10 File Offset: 0x00054F10
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 777495, XrefRangeEnd = 777497, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void get_state_Injected(out Random.State ret)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Random.NativeMethodInfoPtr_get_state_Injected_Private_Static_Void_byref_State_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001BA9 RID: 7081 RVA: 0x00056D58 File Offset: 0x00054F58
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 777497, XrefRangeEnd = 777499, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void set_state_Injected(ref Random.State value)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &value;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Random.NativeMethodInfoPtr_set_state_Injected_Private_Static_Void_byref_State_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001BAA RID: 7082 RVA: 0x00056DA0 File Offset: 0x00054FA0
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 777499, XrefRangeEnd = 777501, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void get_insideUnitSphere_Injected(out Vector3 ret)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Random.NativeMethodInfoPtr_get_insideUnitSphere_Injected_Private_Static_Void_byref_Vector3_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001BAB RID: 7083 RVA: 0x00056DE8 File Offset: 0x00054FE8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 777501, XrefRangeEnd = 777503, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void get_rotation_Injected(out Quaternion ret)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = &ret;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(Random.NativeMethodInfoPtr_get_rotation_Injected_Private_Static_Void_byref_Quaternion_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x06001BAC RID: 7084 RVA: 0x00056E30 File Offset: 0x00055030
		// Note: this type is marked as 'beforefieldinit'.
		static Random()
		{
			Il2CppClassPointerStore<Random>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.CoreModule.dll", "UnityEngine", "Random");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Random>.NativeClassPtr);
			Random.NativeMethodInfoPtr_InitState_Public_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Random>.NativeClassPtr, 100665257);
			Random.NativeMethodInfoPtr_get_state_Public_Static_get_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Random>.NativeClassPtr, 100665258);
			Random.NativeMethodInfoPtr_set_state_Public_Static_set_Void_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Random>.NativeClassPtr, 100665259);
			Random.NativeMethodInfoPtr_Range_Public_Static_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Random>.NativeClassPtr, 100665260);
			Random.NativeMethodInfoPtr_Range_Public_Static_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Random>.NativeClassPtr, 100665261);
			Random.NativeMethodInfoPtr_RandomRangeInt_Private_Static_Int32_Int32_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Random>.NativeClassPtr, 100665262);
			Random.NativeMethodInfoPtr_get_value_Public_Static_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Random>.NativeClassPtr, 100665263);
			Random.NativeMethodInfoPtr_get_insideUnitSphere_Public_Static_get_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Random>.NativeClassPtr, 100665264);
			Random.NativeMethodInfoPtr_get_rotation_Public_Static_get_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Random>.NativeClassPtr, 100665265);
			Random.NativeMethodInfoPtr_ColorHSV_Public_Static_Color_Single_Single_Single_Single_Single_Single_Single_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Random>.NativeClassPtr, 100665266);
			Random.NativeMethodInfoPtr_get_state_Injected_Private_Static_Void_byref_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Random>.NativeClassPtr, 100665267);
			Random.NativeMethodInfoPtr_set_state_Injected_Private_Static_Void_byref_State_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Random>.NativeClassPtr, 100665268);
			Random.NativeMethodInfoPtr_get_insideUnitSphere_Injected_Private_Static_Void_byref_Vector3_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Random>.NativeClassPtr, 100665269);
			Random.NativeMethodInfoPtr_get_rotation_Injected_Private_Static_Void_byref_Quaternion_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<Random>.NativeClassPtr, 100665270);
			Random.GetRandomUnitCircleDelegateField = IL2CPP.ResolveICall<Random.GetRandomUnitCircleDelegate>("UnityEngine.Random::GetRandomUnitCircle");
			Random.get_seedDelegateField = IL2CPP.ResolveICall<Random.get_seedDelegate>("UnityEngine.Random::get_seed");
			Random.set_seedDelegateField = IL2CPP.ResolveICall<Random.set_seedDelegate>("UnityEngine.Random::set_seed");
			Random.get_onUnitSphere_InjectedDelegateField = IL2CPP.ResolveICall<Random.get_onUnitSphere_InjectedDelegate>("UnityEngine.Random::get_onUnitSphere_Injected");
			Random.get_rotationUniform_InjectedDelegateField = IL2CPP.ResolveICall<Random.get_rotationUniform_InjectedDelegate>("UnityEngine.Random::get_rotationUniform_Injected");
		}

		// Token: 0x06001BAD RID: 7085 RVA: 0x000039F2 File Offset: 0x00001BF2
		public Random(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x06001BAE RID: 7086 RVA: 0x00056FC3 File Offset: 0x000551C3
		public static void GetRandomUnitCircle(out Vector2 output)
		{
			Random.GetRandomUnitCircleDelegateField(out output);
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x06001BAF RID: 7087 RVA: 0x00056FD4 File Offset: 0x000551D4
		public static Vector2 insideUnitCircle
		{
			get
			{
				Vector2 vector;
				Random.GetRandomUnitCircle(out vector);
				return vector;
			}
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x06001BB0 RID: 7088 RVA: 0x00056FF0 File Offset: 0x000551F0
		public static Vector3 onUnitSphere
		{
			get
			{
				Vector3 vector;
				Random.get_onUnitSphere_Injected(out vector);
				return vector;
			}
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06001BB1 RID: 7089 RVA: 0x00057008 File Offset: 0x00055208
		public static Quaternion rotationUniform
		{
			get
			{
				Quaternion quaternion;
				Random.get_rotationUniform_Injected(out quaternion);
				return quaternion;
			}
		}

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06001BB2 RID: 7090 RVA: 0x0005701D File Offset: 0x0005521D
		// (set) Token: 0x06001BB3 RID: 7091 RVA: 0x00057029 File Offset: 0x00055229
		public static int seed
		{
			get
			{
				return Random.get_seedDelegateField();
			}
			set
			{
				Random.set_seedDelegateField(value);
			}
		}

		// Token: 0x06001BB4 RID: 7092 RVA: 0x0005703C File Offset: 0x0005523C
		public static float RandomRange(float min, float max)
		{
			return Random.Range(min, max);
		}

		// Token: 0x06001BB5 RID: 7093 RVA: 0x00057058 File Offset: 0x00055258
		public static int RandomRange(int min, int max)
		{
			return Random.Range(min, max);
		}

		// Token: 0x06001BB6 RID: 7094 RVA: 0x00057074 File Offset: 0x00055274
		public static Color ColorHSV()
		{
			return Random.ColorHSV(0f, 1f, 0f, 1f, 0f, 1f, 1f, 1f);
		}

		// Token: 0x06001BB7 RID: 7095 RVA: 0x000570B4 File Offset: 0x000552B4
		public static Color ColorHSV(float hueMin, float hueMax)
		{
			return Random.ColorHSV(hueMin, hueMax, 0f, 1f, 0f, 1f, 1f, 1f);
		}

		// Token: 0x06001BB8 RID: 7096 RVA: 0x000570EC File Offset: 0x000552EC
		public static Color ColorHSV(float hueMin, float hueMax, float saturationMin, float saturationMax)
		{
			return Random.ColorHSV(hueMin, hueMax, saturationMin, saturationMax, 0f, 1f, 1f, 1f);
		}

		// Token: 0x06001BB9 RID: 7097 RVA: 0x0005711C File Offset: 0x0005531C
		public static Color ColorHSV(float hueMin, float hueMax, float saturationMin, float saturationMax, float valueMin, float valueMax)
		{
			return Random.ColorHSV(hueMin, hueMax, saturationMin, saturationMax, valueMin, valueMax, 1f, 1f);
		}

		// Token: 0x06001BBA RID: 7098 RVA: 0x00057145 File Offset: 0x00055345
		public static void get_onUnitSphere_Injected(out Vector3 ret)
		{
			Random.get_onUnitSphere_InjectedDelegateField(out ret);
		}

		// Token: 0x06001BBB RID: 7099 RVA: 0x00057155 File Offset: 0x00055355
		public static void get_rotationUniform_Injected(out Quaternion ret)
		{
			Random.get_rotationUniform_InjectedDelegateField(out ret);
		}

		// Token: 0x04001155 RID: 4437
		private static readonly IntPtr NativeMethodInfoPtr_InitState_Public_Static_Void_Int32_0;

		// Token: 0x04001156 RID: 4438
		private static readonly IntPtr NativeMethodInfoPtr_get_state_Public_Static_get_State_0;

		// Token: 0x04001157 RID: 4439
		private static readonly IntPtr NativeMethodInfoPtr_set_state_Public_Static_set_Void_State_0;

		// Token: 0x04001158 RID: 4440
		private static readonly IntPtr NativeMethodInfoPtr_Range_Public_Static_Single_Single_Single_0;

		// Token: 0x04001159 RID: 4441
		private static readonly IntPtr NativeMethodInfoPtr_Range_Public_Static_Int32_Int32_Int32_0;

		// Token: 0x0400115A RID: 4442
		private static readonly IntPtr NativeMethodInfoPtr_RandomRangeInt_Private_Static_Int32_Int32_Int32_0;

		// Token: 0x0400115B RID: 4443
		private static readonly IntPtr NativeMethodInfoPtr_get_value_Public_Static_get_Single_0;

		// Token: 0x0400115C RID: 4444
		private static readonly IntPtr NativeMethodInfoPtr_get_insideUnitSphere_Public_Static_get_Vector3_0;

		// Token: 0x0400115D RID: 4445
		private static readonly IntPtr NativeMethodInfoPtr_get_rotation_Public_Static_get_Quaternion_0;

		// Token: 0x0400115E RID: 4446
		private static readonly IntPtr NativeMethodInfoPtr_ColorHSV_Public_Static_Color_Single_Single_Single_Single_Single_Single_Single_Single_0;

		// Token: 0x0400115F RID: 4447
		private static readonly IntPtr NativeMethodInfoPtr_get_state_Injected_Private_Static_Void_byref_State_0;

		// Token: 0x04001160 RID: 4448
		private static readonly IntPtr NativeMethodInfoPtr_set_state_Injected_Private_Static_Void_byref_State_0;

		// Token: 0x04001161 RID: 4449
		private static readonly IntPtr NativeMethodInfoPtr_get_insideUnitSphere_Injected_Private_Static_Void_byref_Vector3_0;

		// Token: 0x04001162 RID: 4450
		private static readonly IntPtr NativeMethodInfoPtr_get_rotation_Injected_Private_Static_Void_byref_Quaternion_0;

		// Token: 0x04001163 RID: 4451
		private static readonly Random.GetRandomUnitCircleDelegate GetRandomUnitCircleDelegateField;

		// Token: 0x04001164 RID: 4452
		private static readonly Random.get_seedDelegate get_seedDelegateField;

		// Token: 0x04001165 RID: 4453
		private static readonly Random.set_seedDelegate set_seedDelegateField;

		// Token: 0x04001166 RID: 4454
		private static readonly Random.get_onUnitSphere_InjectedDelegate get_onUnitSphere_InjectedDelegateField;

		// Token: 0x04001167 RID: 4455
		private static readonly Random.get_rotationUniform_InjectedDelegate get_rotationUniform_InjectedDelegateField;

		// Token: 0x02000531 RID: 1329
		[Serializable]
		[StructLayout(2)]
		public struct State
		{
			// Token: 0x06001BBC RID: 7100 RVA: 0x00057168 File Offset: 0x00055368
			// Note: this type is marked as 'beforefieldinit'.
			static State()
			{
				Il2CppClassPointerStore<Random.State>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<Random>.NativeClassPtr, "State");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<Random.State>.NativeClassPtr);
				Random.State.NativeFieldInfoPtr_s0 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Random.State>.NativeClassPtr, "s0");
				Random.State.NativeFieldInfoPtr_s1 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Random.State>.NativeClassPtr, "s1");
				Random.State.NativeFieldInfoPtr_s2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Random.State>.NativeClassPtr, "s2");
				Random.State.NativeFieldInfoPtr_s3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<Random.State>.NativeClassPtr, "s3");
			}

			// Token: 0x06001BBD RID: 7101 RVA: 0x000571E3 File Offset: 0x000553E3
			public Object BoxIl2CppObject()
			{
				return new Object(IL2CPP.il2cpp_value_box(Il2CppClassPointerStore<Random.State>.NativeClassPtr, ref this));
			}

			// Token: 0x04001168 RID: 4456
			private static readonly IntPtr NativeFieldInfoPtr_s0;

			// Token: 0x04001169 RID: 4457
			private static readonly IntPtr NativeFieldInfoPtr_s1;

			// Token: 0x0400116A RID: 4458
			private static readonly IntPtr NativeFieldInfoPtr_s2;

			// Token: 0x0400116B RID: 4459
			private static readonly IntPtr NativeFieldInfoPtr_s3;

			// Token: 0x0400116C RID: 4460
			[FieldOffset(0)]
			public int s0;

			// Token: 0x0400116D RID: 4461
			[FieldOffset(4)]
			public int s1;

			// Token: 0x0400116E RID: 4462
			[FieldOffset(8)]
			public int s2;

			// Token: 0x0400116F RID: 4463
			[FieldOffset(12)]
			public int s3;
		}

		// Token: 0x02000532 RID: 1330
		// (Invoke) Token: 0x06001BBF RID: 7103
		private delegate void GetRandomUnitCircleDelegate([Out] IntPtr output);

		// Token: 0x02000533 RID: 1331
		// (Invoke) Token: 0x06001BC1 RID: 7105
		private delegate int get_seedDelegate();

		// Token: 0x02000534 RID: 1332
		// (Invoke) Token: 0x06001BC3 RID: 7107
		private delegate void set_seedDelegate(int value);

		// Token: 0x02000535 RID: 1333
		// (Invoke) Token: 0x06001BC5 RID: 7109
		private delegate void get_onUnitSphere_InjectedDelegate([Out] IntPtr ret);

		// Token: 0x02000536 RID: 1334
		// (Invoke) Token: 0x06001BC7 RID: 7111
		private delegate void get_rotationUniform_InjectedDelegate([Out] IntPtr ret);
	}
}
