using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Runtime;
using UnityEngine;

namespace RenderHeads.Media.AVProVideo
{
	// Token: 0x02000008 RID: 8
	public class DisplayIMGUI : MonoBehaviour
	{
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00004BB4 File Offset: 0x00002DB4
		// (set) Token: 0x06000096 RID: 150 RVA: 0x00004C0C File Offset: 0x00002E0C
		public unsafe MediaPlayer Player
		{
			[CallerCount(11)]
			[CachedScanResults(RefRangeStart = 29156, RefRangeEnd = 29167, XrefRangeStart = 29156, XrefRangeEnd = 29167, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_get_Player_Public_get_MediaPlayer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				IntPtr intPtr3 = intPtr;
				return (intPtr3 != 0) ? Il2CppObjectPool.Get<MediaPlayer>(intPtr3) : null;
			}
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055749, XrefRangeEnd = 1055751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.Il2CppObjectBaseToPtr(value);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_set_Player_Public_set_Void_MediaPlayer_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00004C68 File Offset: 0x00002E68
		// (set) Token: 0x06000098 RID: 152 RVA: 0x00004CB8 File Offset: 0x00002EB8
		public unsafe ScaleMode ScaleMode
		{
			[CallerCount(16)]
			[CachedScanResults(RefRangeStart = 60426, RefRangeEnd = 60442, XrefRangeStart = 60426, XrefRangeEnd = 60442, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_get_ScaleMode_Public_get_ScaleMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_set_ScaleMode_Public_set_Void_ScaleMode_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000099 RID: 153 RVA: 0x00004D0C File Offset: 0x00002F0C
		// (set) Token: 0x0600009A RID: 154 RVA: 0x00004D5C File Offset: 0x00002F5C
		public unsafe Color Color
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_get_Color_Public_get_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_set_Color_Public_set_Void_Color_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00004DB0 File Offset: 0x00002FB0
		// (set) Token: 0x0600009C RID: 156 RVA: 0x00004E00 File Offset: 0x00003000
		public unsafe bool AllowTransparency
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_get_AllowTransparency_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_set_AllowTransparency_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600009D RID: 157 RVA: 0x00004E54 File Offset: 0x00003054
		// (set) Token: 0x0600009E RID: 158 RVA: 0x00004EA4 File Offset: 0x000030A4
		public unsafe bool UseDepth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_get_UseDepth_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_set_UseDepth_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600009F RID: 159 RVA: 0x00004EF8 File Offset: 0x000030F8
		// (set) Token: 0x060000A0 RID: 160 RVA: 0x00004F48 File Offset: 0x00003148
		public unsafe int Depth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_get_Depth_Public_get_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_set_Depth_Public_set_Void_Int32_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000A1 RID: 161 RVA: 0x00004F9C File Offset: 0x0000319C
		// (set) Token: 0x060000A2 RID: 162 RVA: 0x00004FEC File Offset: 0x000031EC
		public unsafe bool IsAreaFullScreen
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_get_IsAreaFullScreen_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_set_IsAreaFullScreen_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x00005040 File Offset: 0x00003240
		// (set) Token: 0x060000A4 RID: 164 RVA: 0x00005090 File Offset: 0x00003290
		public unsafe float AreaX
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_get_AreaX_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 394899, RefRangeEnd = 394900, XrefRangeStart = 394899, XrefRangeEnd = 394900, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_set_AreaX_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x000050E4 File Offset: 0x000032E4
		// (set) Token: 0x060000A6 RID: 166 RVA: 0x00005134 File Offset: 0x00003334
		public unsafe float AreaY
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_get_AreaY_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 652555, RefRangeEnd = 652556, XrefRangeStart = 652555, XrefRangeEnd = 652556, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_set_AreaY_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x00005188 File Offset: 0x00003388
		// (set) Token: 0x060000A8 RID: 168 RVA: 0x000051D8 File Offset: 0x000033D8
		public unsafe float AreaWidth
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_get_AreaWidth_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 1055751, RefRangeEnd = 1055752, XrefRangeStart = 1055751, XrefRangeEnd = 1055751, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_set_AreaWidth_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x0000522C File Offset: 0x0000342C
		// (set) Token: 0x060000AA RID: 170 RVA: 0x0000527C File Offset: 0x0000347C
		public unsafe float AreaHeight
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_get_AreaHeight_Public_get_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(1)]
			[CachedScanResults(RefRangeStart = 916138, RefRangeEnd = 916139, XrefRangeStart = 916138, XrefRangeEnd = 916139, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_set_AreaHeight_Public_set_Void_Single_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060000AB RID: 171 RVA: 0x000052D0 File Offset: 0x000034D0
		// (set) Token: 0x060000AC RID: 172 RVA: 0x00005320 File Offset: 0x00003520
		public unsafe bool ShowAreaInEditor
		{
			[CallerCount(0)]
			get
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IntPtr* ptr = null;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_get_ShowAreaInEditor_Public_get_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}
			[CallerCount(0)]
			set
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = ref value;
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_set_ShowAreaInEditor_Public_set_Void_Boolean_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}
		}

		// Token: 0x060000AD RID: 173 RVA: 0x00005374 File Offset: 0x00003574
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055752, XrefRangeEnd = 1055775, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Start()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_Start_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000AE RID: 174 RVA: 0x000053B8 File Offset: 0x000035B8
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1055803, RefRangeEnd = 1055804, XrefRangeStart = 1055775, XrefRangeEnd = 1055803, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void Update()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_Update_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x000053FC File Offset: 0x000035FC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055804, XrefRangeEnd = 1055812, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnDestroy()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_OnDestroy_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00005440 File Offset: 0x00003640
		[CallerCount(2)]
		[CachedScanResults(RefRangeStart = 1055835, RefRangeEnd = 1055837, XrefRangeStart = 1055812, XrefRangeEnd = 1055835, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Shader GetRequiredShader()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_GetRequiredShader_Private_Shader_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			IntPtr intPtr3 = intPtr;
			return (intPtr3 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr3) : null;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x00005498 File Offset: 0x00003698
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055837, XrefRangeEnd = 1055861, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void SetupMaterial()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_SetupMaterial_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x000054DC File Offset: 0x000036DC
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055861, XrefRangeEnd = 1055912, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe void OnGUI()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_OnGUI_Private_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00005520 File Offset: 0x00003720
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055912, XrefRangeEnd = 1055920, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe Rect GetAreaRect()
		{
			IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr_GetAreaRect_Public_Rect_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			return *IL2CPP.il2cpp_object_unbox(intPtr);
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00005570 File Offset: 0x00003770
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1055920, XrefRangeEnd = 1055921, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe DisplayIMGUI()
			: this(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr))
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(DisplayIMGUI.NativeMethodInfoPtr__ctor_Public_Void_0, IL2CPP.Il2CppObjectBaseToPtrNotNull(this), (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x000055BC File Offset: 0x000037BC
		// Note: this type is marked as 'beforefieldinit'.
		static DisplayIMGUI()
		{
			Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr = IL2CPP.GetIl2CppClass("AVProVideo.Runtime.dll", "RenderHeads.Media.AVProVideo", "DisplayIMGUI");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr);
			DisplayIMGUI.NativeFieldInfoPtr__mediaPlayer = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, "_mediaPlayer");
			DisplayIMGUI.NativeFieldInfoPtr__scaleMode = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, "_scaleMode");
			DisplayIMGUI.NativeFieldInfoPtr__color = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, "_color");
			DisplayIMGUI.NativeFieldInfoPtr__allowTransparency = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, "_allowTransparency");
			DisplayIMGUI.NativeFieldInfoPtr__useDepth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, "_useDepth");
			DisplayIMGUI.NativeFieldInfoPtr__depth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, "_depth");
			DisplayIMGUI.NativeFieldInfoPtr__isAreaFullScreen = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, "_isAreaFullScreen");
			DisplayIMGUI.NativeFieldInfoPtr__areaX = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, "_areaX");
			DisplayIMGUI.NativeFieldInfoPtr__areaY = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, "_areaY");
			DisplayIMGUI.NativeFieldInfoPtr__areaWidth = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, "_areaWidth");
			DisplayIMGUI.NativeFieldInfoPtr__areaHeight = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, "_areaHeight");
			DisplayIMGUI.NativeFieldInfoPtr__showAreaInEditor = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, "_showAreaInEditor");
			DisplayIMGUI.NativeFieldInfoPtr__shaderAlphaPacking = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, "_shaderAlphaPacking");
			DisplayIMGUI.NativeFieldInfoPtr__material = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, "_material");
			DisplayIMGUI.NativeMethodInfoPtr_get_Player_Public_get_MediaPlayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663365);
			DisplayIMGUI.NativeMethodInfoPtr_set_Player_Public_set_Void_MediaPlayer_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663366);
			DisplayIMGUI.NativeMethodInfoPtr_get_ScaleMode_Public_get_ScaleMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663367);
			DisplayIMGUI.NativeMethodInfoPtr_set_ScaleMode_Public_set_Void_ScaleMode_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663368);
			DisplayIMGUI.NativeMethodInfoPtr_get_Color_Public_get_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663369);
			DisplayIMGUI.NativeMethodInfoPtr_set_Color_Public_set_Void_Color_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663370);
			DisplayIMGUI.NativeMethodInfoPtr_get_AllowTransparency_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663371);
			DisplayIMGUI.NativeMethodInfoPtr_set_AllowTransparency_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663372);
			DisplayIMGUI.NativeMethodInfoPtr_get_UseDepth_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663373);
			DisplayIMGUI.NativeMethodInfoPtr_set_UseDepth_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663374);
			DisplayIMGUI.NativeMethodInfoPtr_get_Depth_Public_get_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663375);
			DisplayIMGUI.NativeMethodInfoPtr_set_Depth_Public_set_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663376);
			DisplayIMGUI.NativeMethodInfoPtr_get_IsAreaFullScreen_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663377);
			DisplayIMGUI.NativeMethodInfoPtr_set_IsAreaFullScreen_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663378);
			DisplayIMGUI.NativeMethodInfoPtr_get_AreaX_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663379);
			DisplayIMGUI.NativeMethodInfoPtr_set_AreaX_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663380);
			DisplayIMGUI.NativeMethodInfoPtr_get_AreaY_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663381);
			DisplayIMGUI.NativeMethodInfoPtr_set_AreaY_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663382);
			DisplayIMGUI.NativeMethodInfoPtr_get_AreaWidth_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663383);
			DisplayIMGUI.NativeMethodInfoPtr_set_AreaWidth_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663384);
			DisplayIMGUI.NativeMethodInfoPtr_get_AreaHeight_Public_get_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663385);
			DisplayIMGUI.NativeMethodInfoPtr_set_AreaHeight_Public_set_Void_Single_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663386);
			DisplayIMGUI.NativeMethodInfoPtr_get_ShowAreaInEditor_Public_get_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663387);
			DisplayIMGUI.NativeMethodInfoPtr_set_ShowAreaInEditor_Public_set_Void_Boolean_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663388);
			DisplayIMGUI.NativeMethodInfoPtr_Start_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663389);
			DisplayIMGUI.NativeMethodInfoPtr_Update_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663390);
			DisplayIMGUI.NativeMethodInfoPtr_OnDestroy_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663391);
			DisplayIMGUI.NativeMethodInfoPtr_GetRequiredShader_Private_Shader_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663392);
			DisplayIMGUI.NativeMethodInfoPtr_SetupMaterial_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663393);
			DisplayIMGUI.NativeMethodInfoPtr_OnGUI_Private_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663394);
			DisplayIMGUI.NativeMethodInfoPtr_GetAreaRect_Public_Rect_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663395);
			DisplayIMGUI.NativeMethodInfoPtr__ctor_Public_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<DisplayIMGUI>.NativeClassPtr, 100663396);
		}

		// Token: 0x060000B6 RID: 182 RVA: 0x000041E8 File Offset: 0x000023E8
		public DisplayIMGUI(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00005984 File Offset: 0x00003B84
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x000059B8 File Offset: 0x00003BB8
		public unsafe MediaPlayer _mediaPlayer
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayIMGUI.NativeFieldInfoPtr__mediaPlayer);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<MediaPlayer>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayIMGUI.NativeFieldInfoPtr__mediaPlayer), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x000059E0 File Offset: 0x00003BE0
		// (set) Token: 0x060000BA RID: 186 RVA: 0x00005A08 File Offset: 0x00003C08
		public unsafe ScaleMode _scaleMode
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayIMGUI.NativeFieldInfoPtr__scaleMode);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayIMGUI.NativeFieldInfoPtr__scaleMode)) = value;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00005A2C File Offset: 0x00003C2C
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00005A54 File Offset: 0x00003C54
		public unsafe Color _color
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayIMGUI.NativeFieldInfoPtr__color);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayIMGUI.NativeFieldInfoPtr__color)) = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00005A78 File Offset: 0x00003C78
		// (set) Token: 0x060000BE RID: 190 RVA: 0x00005AA0 File Offset: 0x00003CA0
		public unsafe bool _allowTransparency
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayIMGUI.NativeFieldInfoPtr__allowTransparency);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayIMGUI.NativeFieldInfoPtr__allowTransparency)) = value;
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000BF RID: 191 RVA: 0x00005AC4 File Offset: 0x00003CC4
		// (set) Token: 0x060000C0 RID: 192 RVA: 0x00005AEC File Offset: 0x00003CEC
		public unsafe bool _useDepth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayIMGUI.NativeFieldInfoPtr__useDepth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayIMGUI.NativeFieldInfoPtr__useDepth)) = value;
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000C1 RID: 193 RVA: 0x00005B10 File Offset: 0x00003D10
		// (set) Token: 0x060000C2 RID: 194 RVA: 0x00005B38 File Offset: 0x00003D38
		public unsafe int _depth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayIMGUI.NativeFieldInfoPtr__depth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayIMGUI.NativeFieldInfoPtr__depth)) = value;
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x060000C3 RID: 195 RVA: 0x00005B5C File Offset: 0x00003D5C
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x00005B84 File Offset: 0x00003D84
		public unsafe bool _isAreaFullScreen
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayIMGUI.NativeFieldInfoPtr__isAreaFullScreen);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayIMGUI.NativeFieldInfoPtr__isAreaFullScreen)) = value;
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00005BA8 File Offset: 0x00003DA8
		// (set) Token: 0x060000C6 RID: 198 RVA: 0x00005BD0 File Offset: 0x00003DD0
		public unsafe float _areaX
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayIMGUI.NativeFieldInfoPtr__areaX);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayIMGUI.NativeFieldInfoPtr__areaX)) = value;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000C7 RID: 199 RVA: 0x00005BF4 File Offset: 0x00003DF4
		// (set) Token: 0x060000C8 RID: 200 RVA: 0x00005C1C File Offset: 0x00003E1C
		public unsafe float _areaY
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayIMGUI.NativeFieldInfoPtr__areaY);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayIMGUI.NativeFieldInfoPtr__areaY)) = value;
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000C9 RID: 201 RVA: 0x00005C40 File Offset: 0x00003E40
		// (set) Token: 0x060000CA RID: 202 RVA: 0x00005C68 File Offset: 0x00003E68
		public unsafe float _areaWidth
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayIMGUI.NativeFieldInfoPtr__areaWidth);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayIMGUI.NativeFieldInfoPtr__areaWidth)) = value;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00005C8C File Offset: 0x00003E8C
		// (set) Token: 0x060000CC RID: 204 RVA: 0x00005CB4 File Offset: 0x00003EB4
		public unsafe float _areaHeight
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayIMGUI.NativeFieldInfoPtr__areaHeight);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayIMGUI.NativeFieldInfoPtr__areaHeight)) = value;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000CD RID: 205 RVA: 0x00005CD8 File Offset: 0x00003ED8
		// (set) Token: 0x060000CE RID: 206 RVA: 0x00005D00 File Offset: 0x00003F00
		public unsafe bool _showAreaInEditor
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayIMGUI.NativeFieldInfoPtr__showAreaInEditor);
				return *intPtr;
			}
			set
			{
				*(IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayIMGUI.NativeFieldInfoPtr__showAreaInEditor)) = value;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000CF RID: 207 RVA: 0x00005D24 File Offset: 0x00003F24
		// (set) Token: 0x060000D0 RID: 208 RVA: 0x00005D4F File Offset: 0x00003F4F
		public unsafe static Shader _shaderAlphaPacking
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(DisplayIMGUI.NativeFieldInfoPtr__shaderAlphaPacking, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Shader>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(DisplayIMGUI.NativeFieldInfoPtr__shaderAlphaPacking, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00005D64 File Offset: 0x00003F64
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x00005D98 File Offset: 0x00003F98
		public unsafe Material _material
		{
			get
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayIMGUI.NativeFieldInfoPtr__material);
				IntPtr intPtr2 = *intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Material>(intPtr2) : null;
			}
			set
			{
				IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(DisplayIMGUI.NativeFieldInfoPtr__material), IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x0400006B RID: 107
		private static readonly IntPtr NativeFieldInfoPtr__mediaPlayer;

		// Token: 0x0400006C RID: 108
		private static readonly IntPtr NativeFieldInfoPtr__scaleMode;

		// Token: 0x0400006D RID: 109
		private static readonly IntPtr NativeFieldInfoPtr__color;

		// Token: 0x0400006E RID: 110
		private static readonly IntPtr NativeFieldInfoPtr__allowTransparency;

		// Token: 0x0400006F RID: 111
		private static readonly IntPtr NativeFieldInfoPtr__useDepth;

		// Token: 0x04000070 RID: 112
		private static readonly IntPtr NativeFieldInfoPtr__depth;

		// Token: 0x04000071 RID: 113
		private static readonly IntPtr NativeFieldInfoPtr__isAreaFullScreen;

		// Token: 0x04000072 RID: 114
		private static readonly IntPtr NativeFieldInfoPtr__areaX;

		// Token: 0x04000073 RID: 115
		private static readonly IntPtr NativeFieldInfoPtr__areaY;

		// Token: 0x04000074 RID: 116
		private static readonly IntPtr NativeFieldInfoPtr__areaWidth;

		// Token: 0x04000075 RID: 117
		private static readonly IntPtr NativeFieldInfoPtr__areaHeight;

		// Token: 0x04000076 RID: 118
		private static readonly IntPtr NativeFieldInfoPtr__showAreaInEditor;

		// Token: 0x04000077 RID: 119
		private static readonly IntPtr NativeFieldInfoPtr__shaderAlphaPacking;

		// Token: 0x04000078 RID: 120
		private static readonly IntPtr NativeFieldInfoPtr__material;

		// Token: 0x04000079 RID: 121
		private static readonly IntPtr NativeMethodInfoPtr_get_Player_Public_get_MediaPlayer_0;

		// Token: 0x0400007A RID: 122
		private static readonly IntPtr NativeMethodInfoPtr_set_Player_Public_set_Void_MediaPlayer_0;

		// Token: 0x0400007B RID: 123
		private static readonly IntPtr NativeMethodInfoPtr_get_ScaleMode_Public_get_ScaleMode_0;

		// Token: 0x0400007C RID: 124
		private static readonly IntPtr NativeMethodInfoPtr_set_ScaleMode_Public_set_Void_ScaleMode_0;

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeMethodInfoPtr_get_Color_Public_get_Color_0;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeMethodInfoPtr_set_Color_Public_set_Void_Color_0;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeMethodInfoPtr_get_AllowTransparency_Public_get_Boolean_0;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeMethodInfoPtr_set_AllowTransparency_Public_set_Void_Boolean_0;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeMethodInfoPtr_get_UseDepth_Public_get_Boolean_0;

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeMethodInfoPtr_set_UseDepth_Public_set_Void_Boolean_0;

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeMethodInfoPtr_get_Depth_Public_get_Int32_0;

		// Token: 0x04000084 RID: 132
		private static readonly IntPtr NativeMethodInfoPtr_set_Depth_Public_set_Void_Int32_0;

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeMethodInfoPtr_get_IsAreaFullScreen_Public_get_Boolean_0;

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeMethodInfoPtr_set_IsAreaFullScreen_Public_set_Void_Boolean_0;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeMethodInfoPtr_get_AreaX_Public_get_Single_0;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeMethodInfoPtr_set_AreaX_Public_set_Void_Single_0;

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeMethodInfoPtr_get_AreaY_Public_get_Single_0;

		// Token: 0x0400008A RID: 138
		private static readonly IntPtr NativeMethodInfoPtr_set_AreaY_Public_set_Void_Single_0;

		// Token: 0x0400008B RID: 139
		private static readonly IntPtr NativeMethodInfoPtr_get_AreaWidth_Public_get_Single_0;

		// Token: 0x0400008C RID: 140
		private static readonly IntPtr NativeMethodInfoPtr_set_AreaWidth_Public_set_Void_Single_0;

		// Token: 0x0400008D RID: 141
		private static readonly IntPtr NativeMethodInfoPtr_get_AreaHeight_Public_get_Single_0;

		// Token: 0x0400008E RID: 142
		private static readonly IntPtr NativeMethodInfoPtr_set_AreaHeight_Public_set_Void_Single_0;

		// Token: 0x0400008F RID: 143
		private static readonly IntPtr NativeMethodInfoPtr_get_ShowAreaInEditor_Public_get_Boolean_0;

		// Token: 0x04000090 RID: 144
		private static readonly IntPtr NativeMethodInfoPtr_set_ShowAreaInEditor_Public_set_Void_Boolean_0;

		// Token: 0x04000091 RID: 145
		private static readonly IntPtr NativeMethodInfoPtr_Start_Private_Void_0;

		// Token: 0x04000092 RID: 146
		private static readonly IntPtr NativeMethodInfoPtr_Update_Public_Void_0;

		// Token: 0x04000093 RID: 147
		private static readonly IntPtr NativeMethodInfoPtr_OnDestroy_Private_Void_0;

		// Token: 0x04000094 RID: 148
		private static readonly IntPtr NativeMethodInfoPtr_GetRequiredShader_Private_Shader_0;

		// Token: 0x04000095 RID: 149
		private static readonly IntPtr NativeMethodInfoPtr_SetupMaterial_Private_Void_0;

		// Token: 0x04000096 RID: 150
		private static readonly IntPtr NativeMethodInfoPtr_OnGUI_Private_Void_0;

		// Token: 0x04000097 RID: 151
		private static readonly IntPtr NativeMethodInfoPtr_GetAreaRect_Public_Rect_0;

		// Token: 0x04000098 RID: 152
		private static readonly IntPtr NativeMethodInfoPtr__ctor_Public_Void_0;
	}
}
