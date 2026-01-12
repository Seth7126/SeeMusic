using System;
using Il2CppInterop.Common.Attributes;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.Runtime;
using Il2CppSystem;
using Il2CppSystem.Collections.Generic;

namespace UnityEngine
{
	// Token: 0x02000023 RID: 35
	public class SendMouseEvents : Object
	{
		// Token: 0x060000A5 RID: 165 RVA: 0x00003C30 File Offset: 0x00001E30
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1179718, RefRangeEnd = 1179719, XrefRangeStart = 1179705, XrefRangeEnd = 1179718, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void UpdateMouse()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SendMouseEvents.NativeMethodInfoPtr_UpdateMouse_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00003C64 File Offset: 0x00001E64
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1179719, XrefRangeEnd = 1179723, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SetMouseMoved()
		{
			IntPtr* ptr = null;
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SendMouseEvents.NativeMethodInfoPtr_SetMouseMoved_Private_Static_Void_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00003C98 File Offset: 0x00001E98
		[CallerCount(0)]
		[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1179723, XrefRangeEnd = 1179842, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void DoSendMouseEvents(int skipRTCameras)
		{
			checked
			{
				IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref skipRTCameras;
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SendMouseEvents.NativeMethodInfoPtr_DoSendMouseEvents_Private_Static_Void_Int32_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
			}
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00003CE0 File Offset: 0x00001EE0
		[CallerCount(1)]
		[CachedScanResults(RefRangeStart = 1179962, RefRangeEnd = 1179963, XrefRangeStart = 1179842, XrefRangeEnd = 1179962, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
		public unsafe static void SendEvents(int i, SendMouseEvents.HitInfo hit)
		{
			IntPtr* ptr;
			checked
			{
				ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
				*ptr = ref i;
			}
			ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(hit));
			IntPtr intPtr2;
			IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SendMouseEvents.NativeMethodInfoPtr_SendEvents_Private_Static_Void_Int32_HitInfo_0, 0, (void**)ptr, ref intPtr2);
			Il2CppException.RaiseExceptionIfNecessary(intPtr2);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00003D44 File Offset: 0x00001F44
		// Note: this type is marked as 'beforefieldinit'.
		static SendMouseEvents()
		{
			Il2CppClassPointerStore<SendMouseEvents>.NativeClassPtr = IL2CPP.GetIl2CppClass("UnityEngine.InputLegacyModule.dll", "UnityEngine", "SendMouseEvents");
			IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SendMouseEvents>.NativeClassPtr);
			SendMouseEvents.NativeFieldInfoPtr_s_MouseUsed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SendMouseEvents>.NativeClassPtr, "s_MouseUsed");
			SendMouseEvents.NativeFieldInfoPtr_m_LastHit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SendMouseEvents>.NativeClassPtr, "m_LastHit");
			SendMouseEvents.NativeFieldInfoPtr_m_MouseDownHit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SendMouseEvents>.NativeClassPtr, "m_MouseDownHit");
			SendMouseEvents.NativeFieldInfoPtr_m_CurrentHit = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SendMouseEvents>.NativeClassPtr, "m_CurrentHit");
			SendMouseEvents.NativeFieldInfoPtr_m_Cameras = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SendMouseEvents>.NativeClassPtr, "m_Cameras");
			SendMouseEvents.NativeFieldInfoPtr_s_GetMouseState = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SendMouseEvents>.NativeClassPtr, "s_GetMouseState");
			SendMouseEvents.NativeFieldInfoPtr_s_MousePosition = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SendMouseEvents>.NativeClassPtr, "s_MousePosition");
			SendMouseEvents.NativeFieldInfoPtr_s_MouseButtonPressedThisFrame = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SendMouseEvents>.NativeClassPtr, "s_MouseButtonPressedThisFrame");
			SendMouseEvents.NativeFieldInfoPtr_s_MouseButtonIsPressed = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SendMouseEvents>.NativeClassPtr, "s_MouseButtonIsPressed");
			SendMouseEvents.NativeMethodInfoPtr_UpdateMouse_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SendMouseEvents>.NativeClassPtr, 100663352);
			SendMouseEvents.NativeMethodInfoPtr_SetMouseMoved_Private_Static_Void_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SendMouseEvents>.NativeClassPtr, 100663353);
			SendMouseEvents.NativeMethodInfoPtr_DoSendMouseEvents_Private_Static_Void_Int32_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SendMouseEvents>.NativeClassPtr, 100663354);
			SendMouseEvents.NativeMethodInfoPtr_SendEvents_Private_Static_Void_Int32_HitInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SendMouseEvents>.NativeClassPtr, 100663355);
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00002ADC File Offset: 0x00000CDC
		public SendMouseEvents(IntPtr pointer)
			: base(pointer)
		{
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000AB RID: 171 RVA: 0x00003E78 File Offset: 0x00002078
		// (set) Token: 0x060000AC RID: 172 RVA: 0x00003E96 File Offset: 0x00002096
		public unsafe static bool s_MouseUsed
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(SendMouseEvents.NativeFieldInfoPtr_s_MouseUsed, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SendMouseEvents.NativeFieldInfoPtr_s_MouseUsed, (void*)(&value));
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00003EA8 File Offset: 0x000020A8
		// (set) Token: 0x060000AE RID: 174 RVA: 0x00003ED3 File Offset: 0x000020D3
		public unsafe static Il2CppReferenceArray<SendMouseEvents.HitInfo> m_LastHit
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SendMouseEvents.NativeFieldInfoPtr_m_LastHit, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<SendMouseEvents.HitInfo>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SendMouseEvents.NativeFieldInfoPtr_m_LastHit, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00003EE8 File Offset: 0x000020E8
		// (set) Token: 0x060000B0 RID: 176 RVA: 0x00003F13 File Offset: 0x00002113
		public unsafe static Il2CppReferenceArray<SendMouseEvents.HitInfo> m_MouseDownHit
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SendMouseEvents.NativeFieldInfoPtr_m_MouseDownHit, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<SendMouseEvents.HitInfo>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SendMouseEvents.NativeFieldInfoPtr_m_MouseDownHit, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x00003F28 File Offset: 0x00002128
		// (set) Token: 0x060000B2 RID: 178 RVA: 0x00003F53 File Offset: 0x00002153
		public unsafe static Il2CppReferenceArray<SendMouseEvents.HitInfo> m_CurrentHit
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SendMouseEvents.NativeFieldInfoPtr_m_CurrentHit, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<SendMouseEvents.HitInfo>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SendMouseEvents.NativeFieldInfoPtr_m_CurrentHit, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x00003F68 File Offset: 0x00002168
		// (set) Token: 0x060000B4 RID: 180 RVA: 0x00003F93 File Offset: 0x00002193
		public unsafe static Il2CppReferenceArray<Camera> m_Cameras
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SendMouseEvents.NativeFieldInfoPtr_m_Cameras, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Il2CppReferenceArray<Camera>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SendMouseEvents.NativeFieldInfoPtr_m_Cameras, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00003FA8 File Offset: 0x000021A8
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x00003FD3 File Offset: 0x000021D3
		public unsafe static Func<KeyValuePair<int, Vector2>> s_GetMouseState
		{
			get
			{
				IntPtr intPtr;
				IL2CPP.il2cpp_field_static_get_value(SendMouseEvents.NativeFieldInfoPtr_s_GetMouseState, (void*)(&intPtr));
				IntPtr intPtr2 = intPtr;
				return (intPtr2 != 0) ? Il2CppObjectPool.Get<Func<KeyValuePair<int, Vector2>>>(intPtr2) : null;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SendMouseEvents.NativeFieldInfoPtr_s_GetMouseState, IL2CPP.Il2CppObjectBaseToPtr(value));
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00003FE8 File Offset: 0x000021E8
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x00004006 File Offset: 0x00002206
		public unsafe static Vector2 s_MousePosition
		{
			get
			{
				Vector2 vector;
				IL2CPP.il2cpp_field_static_get_value(SendMouseEvents.NativeFieldInfoPtr_s_MousePosition, (void*)(&vector));
				return vector;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SendMouseEvents.NativeFieldInfoPtr_s_MousePosition, (void*)(&value));
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x00004018 File Offset: 0x00002218
		// (set) Token: 0x060000BA RID: 186 RVA: 0x00004036 File Offset: 0x00002236
		public unsafe static bool s_MouseButtonPressedThisFrame
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(SendMouseEvents.NativeFieldInfoPtr_s_MouseButtonPressedThisFrame, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SendMouseEvents.NativeFieldInfoPtr_s_MouseButtonPressedThisFrame, (void*)(&value));
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00004048 File Offset: 0x00002248
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00004066 File Offset: 0x00002266
		public unsafe static bool s_MouseButtonIsPressed
		{
			get
			{
				bool flag;
				IL2CPP.il2cpp_field_static_get_value(SendMouseEvents.NativeFieldInfoPtr_s_MouseButtonIsPressed, (void*)(&flag));
				return flag;
			}
			set
			{
				IL2CPP.il2cpp_field_static_set_value(SendMouseEvents.NativeFieldInfoPtr_s_MouseButtonIsPressed, (void*)(&value));
			}
		}

		// Token: 0x0400007D RID: 125
		private static readonly IntPtr NativeFieldInfoPtr_s_MouseUsed;

		// Token: 0x0400007E RID: 126
		private static readonly IntPtr NativeFieldInfoPtr_m_LastHit;

		// Token: 0x0400007F RID: 127
		private static readonly IntPtr NativeFieldInfoPtr_m_MouseDownHit;

		// Token: 0x04000080 RID: 128
		private static readonly IntPtr NativeFieldInfoPtr_m_CurrentHit;

		// Token: 0x04000081 RID: 129
		private static readonly IntPtr NativeFieldInfoPtr_m_Cameras;

		// Token: 0x04000082 RID: 130
		private static readonly IntPtr NativeFieldInfoPtr_s_GetMouseState;

		// Token: 0x04000083 RID: 131
		private static readonly IntPtr NativeFieldInfoPtr_s_MousePosition;

		// Token: 0x04000084 RID: 132
		private static readonly IntPtr NativeFieldInfoPtr_s_MouseButtonPressedThisFrame;

		// Token: 0x04000085 RID: 133
		private static readonly IntPtr NativeFieldInfoPtr_s_MouseButtonIsPressed;

		// Token: 0x04000086 RID: 134
		private static readonly IntPtr NativeMethodInfoPtr_UpdateMouse_Private_Static_Void_0;

		// Token: 0x04000087 RID: 135
		private static readonly IntPtr NativeMethodInfoPtr_SetMouseMoved_Private_Static_Void_0;

		// Token: 0x04000088 RID: 136
		private static readonly IntPtr NativeMethodInfoPtr_DoSendMouseEvents_Private_Static_Void_Int32_0;

		// Token: 0x04000089 RID: 137
		private static readonly IntPtr NativeMethodInfoPtr_SendEvents_Private_Static_Void_Int32_HitInfo_0;

		// Token: 0x02000024 RID: 36
		public sealed class HitInfo : ValueType
		{
			// Token: 0x060000BD RID: 189 RVA: 0x00004078 File Offset: 0x00002278
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1179696, XrefRangeEnd = 1179697, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe void SendMessage(string name)
			{
				IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.ManagedStringToIl2Cpp(name);
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SendMouseEvents.HitInfo.NativeMethodInfoPtr_SendMessage_Public_Void_String_0, IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(this)), (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				}
			}

			// Token: 0x060000BE RID: 190 RVA: 0x000040D8 File Offset: 0x000022D8
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1179697, XrefRangeEnd = 1179701, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static implicit operator bool(SendMouseEvents.HitInfo exists)
			{
				checked
				{
					IntPtr* ptr = stackalloc IntPtr[unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(exists));
					IntPtr intPtr2;
					IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SendMouseEvents.HitInfo.NativeMethodInfoPtr_op_Implicit_Public_Static_Boolean_HitInfo_0, 0, (void**)ptr, ref intPtr2);
					Il2CppException.RaiseExceptionIfNecessary(intPtr2);
					return *IL2CPP.il2cpp_object_unbox(intPtr);
				}
			}

			// Token: 0x060000BF RID: 191 RVA: 0x00004138 File Offset: 0x00002338
			[CallerCount(0)]
			[CachedScanResults(RefRangeStart = 0, RefRangeEnd = 0, XrefRangeStart = 1179701, XrefRangeEnd = 1179705, MetadataInitTokenRva = 0L, MetadataInitFlagRva = 0L)]
			public unsafe static bool Compare(SendMouseEvents.HitInfo lhs, SendMouseEvents.HitInfo rhs)
			{
				IntPtr* ptr;
				checked
				{
					ptr = stackalloc IntPtr[unchecked((UIntPtr)2) * (UIntPtr)sizeof(IntPtr)];
					*ptr = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(lhs));
				}
				ptr[checked(unchecked((UIntPtr)1) * (UIntPtr)sizeof(IntPtr)) / (UIntPtr)sizeof(IntPtr)] = IL2CPP.il2cpp_object_unbox(IL2CPP.Il2CppObjectBaseToPtrNotNull(rhs));
				IntPtr intPtr2;
				IntPtr intPtr = IL2CPP.il2cpp_runtime_invoke(SendMouseEvents.HitInfo.NativeMethodInfoPtr_Compare_Public_Static_Boolean_HitInfo_HitInfo_0, 0, (void**)ptr, ref intPtr2);
				Il2CppException.RaiseExceptionIfNecessary(intPtr2);
				return *IL2CPP.il2cpp_object_unbox(intPtr);
			}

			// Token: 0x060000C0 RID: 192 RVA: 0x000041B4 File Offset: 0x000023B4
			// Note: this type is marked as 'beforefieldinit'.
			static HitInfo()
			{
				Il2CppClassPointerStore<SendMouseEvents.HitInfo>.NativeClassPtr = IL2CPP.GetIl2CppNestedType(Il2CppClassPointerStore<SendMouseEvents>.NativeClassPtr, "HitInfo");
				IL2CPP.il2cpp_runtime_class_init(Il2CppClassPointerStore<SendMouseEvents.HitInfo>.NativeClassPtr);
				SendMouseEvents.HitInfo.NativeFieldInfoPtr_target = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SendMouseEvents.HitInfo>.NativeClassPtr, "target");
				SendMouseEvents.HitInfo.NativeFieldInfoPtr_camera = IL2CPP.GetIl2CppField(Il2CppClassPointerStore<SendMouseEvents.HitInfo>.NativeClassPtr, "camera");
				SendMouseEvents.HitInfo.NativeMethodInfoPtr_SendMessage_Public_Void_String_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SendMouseEvents.HitInfo>.NativeClassPtr, 100663357);
				SendMouseEvents.HitInfo.NativeMethodInfoPtr_op_Implicit_Public_Static_Boolean_HitInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SendMouseEvents.HitInfo>.NativeClassPtr, 100663358);
				SendMouseEvents.HitInfo.NativeMethodInfoPtr_Compare_Public_Static_Boolean_HitInfo_HitInfo_0 = IL2CPP.GetIl2CppMethodByToken(Il2CppClassPointerStore<SendMouseEvents.HitInfo>.NativeClassPtr, 100663359);
			}

			// Token: 0x060000C1 RID: 193 RVA: 0x00004243 File Offset: 0x00002443
			public HitInfo(IntPtr pointer)
				: base(pointer)
			{
			}

			// Token: 0x060000C2 RID: 194 RVA: 0x0000424C File Offset: 0x0000244C
			public HitInfo()
				: base(IL2CPP.il2cpp_object_new(Il2CppClassPointerStore<SendMouseEvents.HitInfo>.NativeClassPtr))
			{
			}

			// Token: 0x17000034 RID: 52
			// (get) Token: 0x060000C3 RID: 195 RVA: 0x00004260 File Offset: 0x00002460
			// (set) Token: 0x060000C4 RID: 196 RVA: 0x00004294 File Offset: 0x00002494
			public unsafe GameObject target
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SendMouseEvents.HitInfo.NativeFieldInfoPtr_target);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<GameObject>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SendMouseEvents.HitInfo.NativeFieldInfoPtr_target), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x17000035 RID: 53
			// (get) Token: 0x060000C5 RID: 197 RVA: 0x000042BC File Offset: 0x000024BC
			// (set) Token: 0x060000C6 RID: 198 RVA: 0x000042F0 File Offset: 0x000024F0
			public unsafe Camera camera
			{
				get
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this) + (IntPtr)IL2CPP.il2cpp_field_get_offset(SendMouseEvents.HitInfo.NativeFieldInfoPtr_camera);
					IntPtr intPtr2 = *intPtr;
					return (intPtr2 != 0) ? Il2CppObjectPool.Get<Camera>(intPtr2) : null;
				}
				set
				{
					IntPtr intPtr = IL2CPP.Il2CppObjectBaseToPtrNotNull(this);
					IL2CPP.il2cpp_gc_wbarrier_set_field(intPtr, intPtr + (IntPtr)IL2CPP.il2cpp_field_get_offset(SendMouseEvents.HitInfo.NativeFieldInfoPtr_camera), IL2CPP.Il2CppObjectBaseToPtr(value));
				}
			}

			// Token: 0x0400008A RID: 138
			private static readonly IntPtr NativeFieldInfoPtr_target;

			// Token: 0x0400008B RID: 139
			private static readonly IntPtr NativeFieldInfoPtr_camera;

			// Token: 0x0400008C RID: 140
			private static readonly IntPtr NativeMethodInfoPtr_SendMessage_Public_Void_String_0;

			// Token: 0x0400008D RID: 141
			private static readonly IntPtr NativeMethodInfoPtr_op_Implicit_Public_Static_Boolean_HitInfo_0;

			// Token: 0x0400008E RID: 142
			private static readonly IntPtr NativeMethodInfoPtr_Compare_Public_Static_Boolean_HitInfo_HitInfo_0;
		}

		// Token: 0x02000025 RID: 37
		public enum LeftMouseButtonState
		{
			// Token: 0x04000090 RID: 144
			NotPressed,
			// Token: 0x04000091 RID: 145
			Pressed,
			// Token: 0x04000092 RID: 146
			PressedThisFrame
		}
	}
}
