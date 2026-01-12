using System;
using CodeStage.AntiCheat.ObscuredTypes;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem.Text;
using UnityEngine;

namespace CodeStage.AntiCheat.Examples
{
	// Token: 0x0200000C RID: 12
	public class ObscuredTypesExamples : MonoBehaviour
	{
		// Token: 0x060000E4 RID: 228 RVA: 0x000055D8 File Offset: 0x000037D8
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157785, XrefRangeEnd = 1157787, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Awake()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredTypesExamples.NativeMethodInfoPtr_Awake_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x0000561C File Offset: 0x0000381C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157787, XrefRangeEnd = 1157845, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredTypesExamples.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00005660 File Offset: 0x00003860
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157845, XrefRangeEnd = 1157857, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void RandomizeObscuredVars()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredTypesExamples.NativeMethodInfoPtr_RandomizeObscuredVars_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x000056A4 File Offset: 0x000038A4
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1157879, RefRangeEnd = 1157880, XrefRangeStart = 1157857, XrefRangeEnd = 1157879, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ObscuredStringExample()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredTypesExamples.NativeMethodInfoPtr_ObscuredStringExample_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x000056E8 File Offset: 0x000038E8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1157939, RefRangeEnd = 1157940, XrefRangeStart = 1157880, XrefRangeEnd = 1157939, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void ObscuredIntExample()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredTypesExamples.NativeMethodInfoPtr_ObscuredIntExample_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0000572C File Offset: 0x0000392C
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1157940, XrefRangeEnd = 1157977, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe ObscuredTypesExamples()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<ObscuredTypesExamples>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(ObscuredTypesExamples.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00005778 File Offset: 0x00003978
		// Note: this type is marked as 'beforefieldinit'.
		static ObscuredTypesExamples()
		{
			Il2CppClassPointerStore<ObscuredTypesExamples>.NativeClassPtr = IL2CPP.GetIl2CppClass("ACTk.Examples.Runtime.dll", "CodeStage.AntiCheat.Examples", "ObscuredTypesExamples");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<ObscuredTypesExamples>.NativeClassPtr);
			ObscuredTypesExamples.NativeFieldInfoPtr_regularString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredTypesExamples>.NativeClassPtr, "regularString");
			ObscuredTypesExamples.NativeFieldInfoPtr_regularInt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredTypesExamples>.NativeClassPtr, "regularInt");
			ObscuredTypesExamples.NativeFieldInfoPtr_regularFloat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredTypesExamples>.NativeClassPtr, "regularFloat");
			ObscuredTypesExamples.NativeFieldInfoPtr_regularVector3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredTypesExamples>.NativeClassPtr, "regularVector3");
			ObscuredTypesExamples.NativeFieldInfoPtr_obscuredString = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredTypesExamples>.NativeClassPtr, "obscuredString");
			ObscuredTypesExamples.NativeFieldInfoPtr_obscuredInt = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredTypesExamples>.NativeClassPtr, "obscuredInt");
			ObscuredTypesExamples.NativeFieldInfoPtr_obscuredFloat = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredTypesExamples>.NativeClassPtr, "obscuredFloat");
			ObscuredTypesExamples.NativeFieldInfoPtr_obscuredVector3 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredTypesExamples>.NativeClassPtr, "obscuredVector3");
			ObscuredTypesExamples.NativeFieldInfoPtr_obscuredBool = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredTypesExamples>.NativeClassPtr, "obscuredBool");
			ObscuredTypesExamples.NativeFieldInfoPtr_obscuredLong = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredTypesExamples>.NativeClassPtr, "obscuredLong");
			ObscuredTypesExamples.NativeFieldInfoPtr_obscuredDouble = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredTypesExamples>.NativeClassPtr, "obscuredDouble");
			ObscuredTypesExamples.NativeFieldInfoPtr_obscuredVector2 = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredTypesExamples>.NativeClassPtr, "obscuredVector2");
			ObscuredTypesExamples.NativeFieldInfoPtr_obscuredDecimal = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredTypesExamples>.NativeClassPtr, "obscuredDecimal");
			ObscuredTypesExamples.NativeFieldInfoPtr_obscuredVector2Int = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredTypesExamples>.NativeClassPtr, "obscuredVector2Int");
			ObscuredTypesExamples.NativeFieldInfoPtr_obscuredVector3Int = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredTypesExamples>.NativeClassPtr, "obscuredVector3Int");
			ObscuredTypesExamples.NativeFieldInfoPtr_logBuilder = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<ObscuredTypesExamples>.NativeClassPtr, "logBuilder");
			ObscuredTypesExamples.NativeMethodInfoPtr_Awake_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredTypesExamples>.NativeClassPtr, 100663373);
			ObscuredTypesExamples.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredTypesExamples>.NativeClassPtr, 100663374);
			ObscuredTypesExamples.NativeMethodInfoPtr_RandomizeObscuredVars_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredTypesExamples>.NativeClassPtr, 100663375);
			ObscuredTypesExamples.NativeMethodInfoPtr_ObscuredStringExample_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredTypesExamples>.NativeClassPtr, 100663376);
			ObscuredTypesExamples.NativeMethodInfoPtr_ObscuredIntExample_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredTypesExamples>.NativeClassPtr, 100663377);
			ObscuredTypesExamples.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<ObscuredTypesExamples>.NativeClassPtr, 100663378);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00002448 File Offset: 0x00000648
		public ObscuredTypesExamples(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000EC RID: 236 RVA: 0x00005960 File Offset: 0x00003B60
		// (set) Token: 0x060000ED RID: 237 RVA: 0x00005989 File Offset: 0x00003B89
		public unsafe string regularString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_regularString);
				return IL2CPP.Il2CppStringToManaged(*intPtr);
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_regularString), IL2CPP.ManagedStringToIl2Cpp(value));
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000EE RID: 238 RVA: 0x000059B0 File Offset: 0x00003BB0
		// (set) Token: 0x060000EF RID: 239 RVA: 0x000059D8 File Offset: 0x00003BD8
		public unsafe int regularInt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_regularInt);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_regularInt)) = value;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x000059FC File Offset: 0x00003BFC
		// (set) Token: 0x060000F1 RID: 241 RVA: 0x00005A24 File Offset: 0x00003C24
		public unsafe float regularFloat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_regularFloat);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_regularFloat)) = value;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x00005A48 File Offset: 0x00003C48
		// (set) Token: 0x060000F3 RID: 243 RVA: 0x00005A70 File Offset: 0x00003C70
		public unsafe Vector3 regularVector3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_regularVector3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_regularVector3)) = value;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x00005A94 File Offset: 0x00003C94
		// (set) Token: 0x060000F5 RID: 245 RVA: 0x00005AC8 File Offset: 0x00003CC8
		public unsafe ObscuredString obscuredString
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_obscuredString);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<ObscuredString>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_obscuredString), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x00005AF0 File Offset: 0x00003CF0
		// (set) Token: 0x060000F7 RID: 247 RVA: 0x00005B18 File Offset: 0x00003D18
		public unsafe ObscuredInt obscuredInt
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_obscuredInt);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_obscuredInt)) = value;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x00005B3C File Offset: 0x00003D3C
		// (set) Token: 0x060000F9 RID: 249 RVA: 0x00005B64 File Offset: 0x00003D64
		public unsafe ObscuredFloat obscuredFloat
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_obscuredFloat);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_obscuredFloat)) = value;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060000FA RID: 250 RVA: 0x00005B88 File Offset: 0x00003D88
		// (set) Token: 0x060000FB RID: 251 RVA: 0x00005BB0 File Offset: 0x00003DB0
		public unsafe ObscuredVector3 obscuredVector3
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_obscuredVector3);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_obscuredVector3)) = value;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060000FC RID: 252 RVA: 0x00005BD4 File Offset: 0x00003DD4
		// (set) Token: 0x060000FD RID: 253 RVA: 0x00005BFC File Offset: 0x00003DFC
		public unsafe ObscuredBool obscuredBool
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_obscuredBool);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_obscuredBool)) = value;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060000FE RID: 254 RVA: 0x00005C20 File Offset: 0x00003E20
		// (set) Token: 0x060000FF RID: 255 RVA: 0x00005C48 File Offset: 0x00003E48
		public unsafe ObscuredLong obscuredLong
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_obscuredLong);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_obscuredLong)) = value;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000100 RID: 256 RVA: 0x00005C6C File Offset: 0x00003E6C
		// (set) Token: 0x06000101 RID: 257 RVA: 0x00005C94 File Offset: 0x00003E94
		public unsafe ObscuredDouble obscuredDouble
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_obscuredDouble);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_obscuredDouble)) = value;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000102 RID: 258 RVA: 0x00005CB8 File Offset: 0x00003EB8
		// (set) Token: 0x06000103 RID: 259 RVA: 0x00005CE0 File Offset: 0x00003EE0
		public unsafe ObscuredVector2 obscuredVector2
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_obscuredVector2);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_obscuredVector2)) = value;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00005D04 File Offset: 0x00003F04
		// (set) Token: 0x06000105 RID: 261 RVA: 0x00005D2C File Offset: 0x00003F2C
		public unsafe ObscuredDecimal obscuredDecimal
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_obscuredDecimal);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_obscuredDecimal)) = value;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000106 RID: 262 RVA: 0x00005D50 File Offset: 0x00003F50
		// (set) Token: 0x06000107 RID: 263 RVA: 0x00005D78 File Offset: 0x00003F78
		public unsafe ObscuredVector2Int obscuredVector2Int
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_obscuredVector2Int);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_obscuredVector2Int)) = value;
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000108 RID: 264 RVA: 0x00005D9C File Offset: 0x00003F9C
		// (set) Token: 0x06000109 RID: 265 RVA: 0x00005DC4 File Offset: 0x00003FC4
		public unsafe ObscuredVector3Int obscuredVector3Int
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_obscuredVector3Int);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_obscuredVector3Int)) = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600010A RID: 266 RVA: 0x00005DE8 File Offset: 0x00003FE8
		// (set) Token: 0x0600010B RID: 267 RVA: 0x00005E1C File Offset: 0x0000401C
		public unsafe StringBuilder logBuilder
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_logBuilder);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<StringBuilder>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(ObscuredTypesExamples.NativeFieldInfoPtr_logBuilder), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x04000094 RID: 148
		private static readonly IntPtr NativeFieldInfoPtr_regularString;

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeFieldInfoPtr_regularInt;

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeFieldInfoPtr_regularFloat;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeFieldInfoPtr_regularVector3;

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeFieldInfoPtr_obscuredString;

		// Token: 0x04000099 RID: 153
		private static readonly IntPtr NativeFieldInfoPtr_obscuredInt;

		// Token: 0x0400009A RID: 154
		private static readonly IntPtr NativeFieldInfoPtr_obscuredFloat;

		// Token: 0x0400009B RID: 155
		private static readonly IntPtr NativeFieldInfoPtr_obscuredVector3;

		// Token: 0x0400009C RID: 156
		private static readonly IntPtr NativeFieldInfoPtr_obscuredBool;

		// Token: 0x0400009D RID: 157
		private static readonly IntPtr NativeFieldInfoPtr_obscuredLong;

		// Token: 0x0400009E RID: 158
		private static readonly IntPtr NativeFieldInfoPtr_obscuredDouble;

		// Token: 0x0400009F RID: 159
		private static readonly IntPtr NativeFieldInfoPtr_obscuredVector2;

		// Token: 0x040000A0 RID: 160
		private static readonly IntPtr NativeFieldInfoPtr_obscuredDecimal;

		// Token: 0x040000A1 RID: 161
		private static readonly IntPtr NativeFieldInfoPtr_obscuredVector2Int;

		// Token: 0x040000A2 RID: 162
		private static readonly IntPtr NativeFieldInfoPtr_obscuredVector3Int;

		// Token: 0x040000A3 RID: 163
		private static readonly IntPtr NativeFieldInfoPtr_logBuilder;

		// Token: 0x040000A4 RID: 164
		private static readonly IntPtr NativeMethodInfoPtr_Awake_Private_Void_0;

		// Token: 0x040000A5 RID: 165
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x040000A6 RID: 166
		private static readonly IntPtr NativeMethodInfoPtr_RandomizeObscuredVars_Private_Void_0;

		// Token: 0x040000A7 RID: 167
		private static readonly IntPtr NativeMethodInfoPtr_ObscuredStringExample_Private_Void_0;

		// Token: 0x040000A8 RID: 168
		private static readonly IntPtr NativeMethodInfoPtr_ObscuredIntExample_Private_Void_0;

		// Token: 0x040000A9 RID: 169
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
